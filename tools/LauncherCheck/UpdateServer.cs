using System.Net;

/// <summary>An address for updates, on this computer: files by name, and ways to go wrong.</summary>
internal sealed class UpdateServer : IDisposable
{
    private readonly HttpListener _listener = new();
    public readonly string Address;
    public readonly Dictionary<string, byte[]> Files = [];
    /// <summary>What was asked, and the names of its headers with what they said.</summary>
    public readonly List<(string Name, string Headers)> Asked = [];
    /// <summary>A file of more than this stops here: the connection is cut, or goes silent when there is something to do.</summary>
    public int? CutAt { get; set; }
    public Action? Silent { get; set; }

    public UpdateServer(int port)
    {
        Address = $"http://127.0.0.1:{port}/";
        _listener.Prefixes.Add(Address);
        _listener.Start();
        _ = Task.Run(Serve);
    }

    private async Task Serve()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception e) when (e is HttpListenerException or ObjectDisposedException)
            {
                return;
            }
            try
            {
                await Answer(context);
            }
            catch (HttpListenerException) { }   // it was given up over there
        }
    }

    private async Task Answer(HttpListenerContext context)
    {
        string name = context.Request.Url!.AbsolutePath[1..];
        lock (Asked)
            Asked.Add((name, string.Join(", ", context.Request.Headers.AllKeys.Order().Select(k => $"{k}: {context.Request.Headers[k]}"))));
        HttpListenerResponse answer = context.Response;
        if (!Files.TryGetValue(name, out byte[]? file))
        {
            answer.StatusCode = 404;
            answer.Close();
            return;
        }
        answer.ContentLength64 = file.Length;
        if (CutAt is not { } cut || file.Length <= cut)
        {
            await answer.OutputStream.WriteAsync(file);
            answer.Close();
            return;
        }
        await answer.OutputStream.WriteAsync(file.AsMemory(0, cut));
        await answer.OutputStream.FlushAsync();
        if (Silent != null)
        {
            Silent();
            await Task.Delay(1500);
        }
        answer.Abort();
    }

    public void Dispose() => _listener.Close();
}
