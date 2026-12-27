using System.Runtime.InteropServices;

namespace Norforge.Achievements;

/// <summary>What is used of rcheevos 12.5 (rc_client.h), for 64-bit systems.</summary>
internal static unsafe partial class Native
{
    private const string Library = "rcheevos";

    public const int Ok = 0, AccessDenied = -33, InvalidCredentials = -34, ExpiredToken = -35;
    /// <summary>In the place of the server's answer: there was none, it may be asked again.</summary>
    public const int NoAnswer = -2;

    public enum EventKind : uint
    {
        Earned = 1, ChallengeShown = 5, ChallengeHidden, ProgressShown, ProgressHidden, ProgressChanged,
        GameCompleted = 15, ServerError, Disconnected, Reconnected,
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Request
    {
        public byte* Url, PostData, ContentType;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Response
    {
        public byte* Body;
        public nuint Length;
        public int Status;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Achievement
    {
        public byte* Title, Description;
        public fixed byte Badge[8];
        public fixed byte Progress[24];
        public float Percent;
        public uint Id, Points;
        public long UnlockTime;
        public byte State, Category, Bucket, Unlocked;
        public float Rarity, RarityHardcore;
        public byte Type;
        public byte* BadgeUrl, BadgeLockedUrl;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct ServerError
    {
        public byte* Message, Api;
        public int Result;
        public uint RelatedId;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Event
    {
        public EventKind Kind;
        public Achievement* Achievement;
        public void* Leaderboard, Tracker, Scoreboard;
        public ServerError* Error;
        public void* Subset;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Bucket
    {
        public Achievement** Achievements;
        public uint Count;
        public byte* Label;
        public uint SubsetId;
        public byte Kind;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct AchievementList
    {
        public Bucket* Buckets;
        public uint Count;
    }

    /// <summary>Its beginning.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct User
    {
        public byte* DisplayName, Name, Token;
        public uint Score, CasualScore;
    }

    [LibraryImport(Library)] public static partial nint rc_client_create(delegate* unmanaged[Cdecl]<uint, byte*, uint, nint, uint> read, delegate* unmanaged[Cdecl]<Request*, nint, nint, nint, void> call);
    [LibraryImport(Library)] public static partial void rc_client_destroy(nint client);
    [LibraryImport(Library)] public static partial void rc_client_set_hardcore_enabled(nint client, int enabled);
    [LibraryImport(Library)] public static partial int rc_client_get_hardcore_enabled(nint client);
    [LibraryImport(Library)] public static partial void rc_client_set_userdata(nint client, nint data);
    [LibraryImport(Library)] public static partial nint rc_client_get_userdata(nint client);
    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)] public static partial void rc_client_set_host(nint client, string host);
    [LibraryImport(Library)] public static partial nuint rc_client_get_user_agent_clause(nint client, byte* buffer, nuint size);
    [LibraryImport(Library)] public static partial void rc_client_set_event_handler(nint client, delegate* unmanaged[Cdecl]<Event*, nint, void> handler);
    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)] public static partial nint rc_client_begin_login_with_password(nint client, string name, string password, delegate* unmanaged[Cdecl]<int, byte*, nint, nint, void> done, nint data);
    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)] public static partial nint rc_client_begin_login_with_token(nint client, string name, string token, delegate* unmanaged[Cdecl]<int, byte*, nint, nint, void> done, nint data);
    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)] public static partial nint rc_client_begin_load_game(nint client, string hash, delegate* unmanaged[Cdecl]<int, byte*, nint, nint, void> done, nint data);
    [LibraryImport(Library)] public static partial User* rc_client_get_user_info(nint client);
    [LibraryImport(Library)] public static partial AchievementList* rc_client_create_achievement_list(nint client, int category, int grouping);
    [LibraryImport(Library)] public static partial void rc_client_destroy_achievement_list(AchievementList* list);
    [LibraryImport(Library)] public static partial void rc_client_do_frame(nint client);
    [LibraryImport(Library)] public static partial void rc_client_idle(nint client);
}
