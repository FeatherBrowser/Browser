namespace FeatherBrowser.Domain.Models;

internal sealed class BrowserSettings
{
    public List<QuickLink> QuickLinks { get; set; } =
    [
        new() { Name = "YouTube", Url = "https://www.youtube.com/" },
        new() { Name = "Twitch", Url = "https://www.twitch.tv/" },
        new() { Name = "Reddit", Url = "https://www.reddit.com/" },
        new() { Name = "Spotify", Url = "https://open.spotify.com/" },
        new() { Name = "Notion", Url = "https://www.notion.so/" },
        new() { Name = "GitHub", Url = "https://github.com/" }
    ];
    public int BackgroundGraceSeconds { get; set; } = 10;
    public int SettingsSchemaVersion { get; set; }
    public bool EcoMode { get; set; } = true;
    public bool GameMode { get; set; }
    public bool MuteBackgroundTabs { get; set; }
    public bool ShieldEnabled { get; set; } = true;
    public bool StrictBlocking { get; set; } = true;
    public bool CosmeticBlocking { get; set; } = true;
    public bool BlockThirdPartyTrackers { get; set; } = true;
    public int SleepAfterSeconds { get; set; } = 10;
    public bool LowMemoryMode { get; set; } = true;
    public int MaxLoadedTabs { get; set; } = 3;
    public int UnloadAfterSeconds { get; set; } = 60;
    public bool KeepAudioTabsLoaded { get; set; } = true;
    public bool StripTrackingParameters { get; set; } = true;
    public string SearchEngine { get; set; } = "Google";
    public bool RestorePreviousSession { get; set; } = true;
    public bool CompactUi { get; set; }
    public string ThemeStyle { get; set; } = "System";
    public string AccentColor { get; set; } = string.Empty;
    public bool ShowStatusBar { get; set; } = true;
    public bool AutoMemoryGuard { get; set; } = true;
    public int MemoryGuardMb { get; set; } = 1200;
    public bool HibernateWhenMinimized { get; set; } = true;
    public bool CrashRecoveryAutosave { get; set; } = true;
    public int LastActiveSessionIndex { get; set; }
    public List<string> KeepAliveSites { get; set; } = [];
    public bool OfferToSavePasswords { get; set; } = true;
    public List<string> NeverSavePasswordSites { get; set; } = [];
    public List<string> AllowlistedSites { get; set; } = [];
    public List<string> CustomBlockRules { get; set; } = [];
    public bool ShowWorkspaceSidebar { get; set; } = true;
    public bool AdaptiveMemoryMode { get; set; } = true;
    public bool ColdUnloadOtherWorkspaces { get; set; } = true;
    public string ActiveWorkspace { get; set; } = "Main";
    public List<string> Workspaces { get; set; } = ["Main", "Gaming", "Work"];
    public string StartupMode { get; set; } = "Restore";
    public bool BlockNotificationPrompts { get; set; } = true;
    public bool SendDoNotTrack { get; set; } = true;
    public bool FirstRunCompleted { get; set; }
    public bool DataBackupsEnabled { get; set; } = true;
    public bool SyncEnabled { get; set; }
    public bool AutoSyncEnabled { get; set; } = true;
    public int AutoSyncMinutes { get; set; } = 5;
    public bool SyncHistory { get; set; }
    public bool SyncOpenTabs { get; set; }
    public string InstallationId { get; set; } = "";
    public Dictionary<string, string> SitePermissions { get; set; } = new();
    public Dictionary<string, double> SiteZoom { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}