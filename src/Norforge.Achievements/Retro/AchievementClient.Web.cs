using System.Text;

namespace Norforge.Achievements;

// What goes to RetroAchievements and comes back, on other threads
public sealed partial class AchievementClient
{
    /// <summary>A badge's picture; null: it could not be had.</summary>
    public async Task<byte[]?> Download(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? at) || at.Scheme != Uri.UriSchemeHttps && !(_local && at.IsLoopback))
            return null;
        try
        {
            return await _http.GetByteArrayAsync(at, _closed.Token).ConfigureAwait(false);
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or IOException)
        {
            return null;
        }
    }

    private async Task Send(string url, string post, string kind, nint callback, nint data)
    {
        byte[] body;
        int status;
        try
        {
            var at = new Uri(url);
            if (at.Scheme != Uri.UriSchemeHttps && !_local)
                throw new HttpRequestException("not a safe address");   // the player's token is in it
            using var request = new HttpRequestMessage(post.Length > 0 ? HttpMethod.Post : HttpMethod.Get, at);
            if (post.Length > 0)
            {
                request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(post));
                request.Content.Headers.TryAddWithoutValidation("Content-Type", kind.Length > 0 ? kind : "application/x-www-form-urlencoded");
            }
            using HttpResponseMessage response = await _http.SendAsync(request, _closed.Token).ConfigureAwait(false);
            body = await response.Content.ReadAsByteArrayAsync(_closed.Token).ConfigureAwait(false);
            status = (int)response.StatusCode;
        }
        catch (Exception e)
        {
            body = Encoding.UTF8.GetBytes(e is OperationCanceledException ? "RetroAchievements did not answer" : "RetroAchievements cannot be reached");
            status = Native.NoAnswer;
        }
        _answers.Enqueue(new(callback, data, [.. body, 0], status));
    }
}
