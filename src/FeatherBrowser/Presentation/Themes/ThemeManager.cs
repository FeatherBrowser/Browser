using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace FeatherBrowser.Presentation.Themes;

internal static class ThemeManager
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    private static readonly Dictionary<string, (string Dark, string Light)> Palette = new()
    {
        ["ChromeBrush"] = ("#1F1F1F", "#F3F3F3"),
        ["ContentBrush"] = ("#181818", "#FFFFFF"),
        ["TabActiveBrush"] = ("#333333", "#FFFFFF"),
        ["TabHoverBrush"] = ("#2A2A2A", "#E7E7E7"),
        ["FieldBrush"] = ("#2B2B2B", "#FFFFFF"),
        ["FieldHoverBrush"] = ("#323232", "#FBFBFB"),
        ["FieldBorderBrush"] = ("#2B2B2B", "#D9D9D9"),
        ["DividerBrush"] = ("#2D2D2D", "#E0E0E0"),
        ["BorderBrush"] = ("#3B3B3B", "#D1D1D1"),
        ["HoverBrush"] = ("#17FFFFFF", "#0F000000"),
        ["PressedBrush"] = ("#24FFFFFF", "#1C000000"),
        ["TextPrimaryBrush"] = ("#E6E6E6", "#1B1B1B"),
        ["TextSecondaryBrush"] = ("#A3A3A3", "#5C5C5C"),
        ["TextMutedBrush"] = ("#757575", "#8A8A8A"),
        ["AccentBrush"] = ("#5AA2F0", "#0F6CBD"),
        ["AccentTextBrush"] = ("#0E1520", "#FFFFFF"),
        ["AccentSubtleBrush"] = ("#24384F", "#DDEBF9"),
        ["SuccessBrush"] = ("#5DC28C", "#107C41"),
        ["WarningBrush"] = ("#E2A33C", "#9D5D00"),
        ["DangerBrush"] = ("#EF6B6B", "#C42B1C"),
        ["MenuBrush"] = ("#272727", "#FFFFFF"),
        ["MenuBorderBrush"] = ("#3A3A3A", "#D6D6D6"),
        ["MenuHoverBrush"] = ("#343434", "#F0F0F0"),
        ["ScrimBrush"] = ("#99000000", "#59000000"),
        ["CaptionCloseHoverBrush"] = ("#C42B1C", "#C42B1C"),
        ["CaptionCloseTextBrush"] = ("#FFFFFF", "#FFFFFF"),
        ["PrivateChromeBrush"] = ("#2A2433", "#ECE7F4"),
        ["PrivateTabActiveBrush"] = ("#3B3248", "#FBF9FE"),
    };

    private static readonly Dictionary<string, string> Aliases = new()
    {
        ["ChromeBackground"] = "ChromeBrush",
        ["ToolbarBackground"] = "ChromeBrush",
        ["TabBackground"] = "ChromeBrush",
        ["TabActiveBackground"] = "TabActiveBrush",
        ["ControlBackground"] = "FieldBrush",
        ["ControlHover"] = "HoverBrush",
        ["ControlPressed"] = "PressedBrush",
        ["PanelBackground"] = "MenuBrush",
        ["PanelBorder"] = "BorderBrush",
        ["TextPrimary"] = "TextPrimaryBrush",
        ["TextSecondary"] = "TextSecondaryBrush",
        ["TextMuted"] = "TextMutedBrush",
        ["Accent"] = "AccentBrush",
        ["AccentSoft"] = "AccentSubtleBrush",
        ["GameAccent"] = "SuccessBrush",
        ["Danger"] = "DangerBrush",
        ["MenuSurface"] = "MenuBrush",
        ["MenuOutline"] = "MenuBorderBrush",
    };

    private static readonly Dictionary<string, Dictionary<string, string>> Styles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Midnight"] = new()
        {
            ["ChromeBrush"] = "#0F1424", ["ContentBrush"] = "#0B0F1C", ["TabActiveBrush"] = "#1C2540",
            ["TabHoverBrush"] = "#172038", ["FieldBrush"] = "#182036", ["FieldHoverBrush"] = "#1D2742",
            ["FieldBorderBrush"] = "#182036", ["DividerBrush"] = "#1B2440", ["BorderBrush"] = "#2A3658",
            ["MenuBrush"] = "#151C32", ["MenuBorderBrush"] = "#2A3658", ["MenuHoverBrush"] = "#1F2A48",
        },
        ["Black"] = new()
        {
            ["ChromeBrush"] = "#000000", ["ContentBrush"] = "#000000", ["TabActiveBrush"] = "#1A1A1A",
            ["TabHoverBrush"] = "#111111", ["FieldBrush"] = "#121212", ["FieldHoverBrush"] = "#181818",
            ["FieldBorderBrush"] = "#1E1E1E", ["DividerBrush"] = "#1A1A1A", ["BorderBrush"] = "#2A2A2A",
            ["MenuBrush"] = "#0E0E0E", ["MenuBorderBrush"] = "#2A2A2A", ["MenuHoverBrush"] = "#1A1A1A",
        },
        ["Forest"] = new()
        {
            ["ChromeBrush"] = "#121A16", ["ContentBrush"] = "#0E1411", ["TabActiveBrush"] = "#22332B",
            ["TabHoverBrush"] = "#1B2A23", ["FieldBrush"] = "#1A2620", ["FieldHoverBrush"] = "#20302A",
            ["FieldBorderBrush"] = "#1A2620", ["DividerBrush"] = "#1F2D26", ["BorderBrush"] = "#2F4439",
            ["MenuBrush"] = "#17211C", ["MenuBorderBrush"] = "#2F4439", ["MenuHoverBrush"] = "#20302A",
        },
    };

    private static readonly Dictionary<string, (string Dark, string Light)> AccentPresets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Blue"] = ("#5AA2F0", "#0F6CBD"),
        ["Violet"] = ("#A78BFA", "#6D4AC4"),
        ["Pink"] = ("#F472B6", "#C2347A"),
        ["Red"] = ("#EF6B6B", "#C42B1C"),
        ["Orange"] = ("#F59E4B", "#B55F00"),
        ["Green"] = ("#5DC28C", "#107C41"),
        ["Teal"] = ("#3CC7C0", "#0F7B76"),
    };

    private static readonly string[] StyleNames = ["System", "Dark", "Light", "Midnight", "Black", "Forest"];

    private static readonly Dictionary<string, SolidColorBrush> Brushes = new(StringComparer.Ordinal);
    private static volatile string _internalPageCss = string.Empty;
    private static bool _initialized;

    public static bool IsDark { get; private set; } = true;

    public static string Style { get; private set; } = "System";

    public static string Accent { get; private set; } = string.Empty;

    public static string InternalPageCss => _internalPageCss;

    public static string NormalizeStyle(string? style) =>
        StyleNames.FirstOrDefault(name => name.Equals(style?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? "System";

    public static string NormalizeAccent(string? accent)
    {
        string value = accent?.Trim() ?? string.Empty;
        if (value.Length == 0)
            return string.Empty;
        if (AccentPresets.Keys.FirstOrDefault(name => name.Equals(value, StringComparison.OrdinalIgnoreCase)) is { } preset)
            return preset;
        return Regex.IsMatch(value, "^#[0-9A-Fa-f]{6}$") ? value.ToUpperInvariant() : string.Empty;
    }

    public static bool? ForcedDarkMode => Environment.GetEnvironmentVariable("FEATHER_THEME")?.ToLowerInvariant() switch
    {
        "dark" => true,
        "light" => false,
        _ => null
    };

    public static event EventHandler? ThemeChanged;

    public static void Initialize(Application application)
    {
        if (_initialized)
            return;

        _initialized = true;
        IsDark = !SystemUsesLightTheme();

        foreach ((string key, (string dark, string light)) in Palette)
        {
            var brush = new SolidColorBrush(Parse(IsDark ? dark : light));
            Brushes[key] = brush;
            application.Resources[key] = brush;
        }

        foreach ((string alias, string key) in Aliases)
            application.Resources[alias] = Brushes[key];

        SystemEvents.UserPreferenceChanged += (_, e) =>
        {
            if (e.Category is UserPreferenceCategory.General or UserPreferenceCategory.Color)
                application.Dispatcher.BeginInvoke(Refresh);
        };
    }

    public static SolidColorBrush Brush(string key) => Brushes[key];

    public static Color ColorOf(string key) => Brushes[key].Color;

    public static void Refresh() => Recompute(force: false);

    public static void ApplyAppearance(string? style, string? accent)
    {
        if (!_initialized)
            return;

        string newStyle = NormalizeStyle(style);
        string newAccent = NormalizeAccent(accent);
        if (newStyle == Style && newAccent == Accent)
            return;

        Style = newStyle;
        Accent = newAccent;
        Recompute(force: true);
    }

    private static void Recompute(bool force)
    {
        bool dark = Style switch
        {
            "Light" => false,
            "Dark" or "Midnight" or "Black" or "Forest" => true,
            _ => !SystemUsesLightTheme()
        };
        bool modeChanged = dark != IsDark;
        IsDark = dark;

        Styles.TryGetValue(Style, out Dictionary<string, string>? overrides);
        foreach ((string key, (string darkValue, string lightValue)) in Palette)
        {
            string hex = dark ? darkValue : lightValue;
            if (dark && overrides is not null && overrides.TryGetValue(key, out string? custom))
                hex = custom;
            Brushes[key].Color = Parse(hex);
        }

        if (Accent.Length > 0 || overrides is not null)
            ApplyAccent(dark);
        _internalPageCss = BuildInternalPageCss();

        if (force || modeChanged)
            ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    private static void ApplyAccent(bool dark)
    {
        string name = Accent.Length > 0 ? Accent : (Style == "Forest" ? "Green" : "Blue");
        Color accent;
        if (name.StartsWith('#'))
            accent = Parse(name);
        else if (AccentPresets.TryGetValue(name, out (string Dark, string Light) preset))
            accent = Parse(dark ? preset.Dark : preset.Light);
        else
            accent = Parse(dark ? "#5AA2F0" : "#0F6CBD");

        double luminance = (0.299 * accent.R + 0.587 * accent.G + 0.114 * accent.B) / 255d;
        Brushes["AccentBrush"].Color = accent;
        Brushes["AccentTextBrush"].Color = luminance > 0.55 ? Parse("#0E1520") : Colors.White;
        Brushes["AccentSubtleBrush"].Color = Blend(Brushes["ContentBrush"].Color, accent, dark ? 0.24 : 0.16);
    }

    private static Color Blend(Color baseColor, Color top, double amount) => Color.FromRgb(
        (byte)Math.Round(baseColor.R + (top.R - baseColor.R) * amount),
        (byte)Math.Round(baseColor.G + (top.G - baseColor.G) * amount),
        (byte)Math.Round(baseColor.B + (top.B - baseColor.B) * amount));

    private static string BuildInternalPageCss()
    {
        if (Style == "System" && Accent.Length == 0)
            return string.Empty;

        static string Css(Color c) => c.A == 255
            ? $"#{c.R:X2}{c.G:X2}{c.B:X2}"
            : string.Create(CultureInfo.InvariantCulture, $"rgba({c.R},{c.G},{c.B},{c.A / 255d:0.###})");

        (string Variable, string Key)[] map =
        [
            ("--bg", "ContentBrush"), ("--surface", "ChromeBrush"), ("--surface-2", "TabHoverBrush"),
            ("--field", "FieldBrush"), ("--border", "BorderBrush"), ("--divider", "DividerBrush"),
            ("--text", "TextPrimaryBrush"), ("--text-2", "TextSecondaryBrush"), ("--text-3", "TextMutedBrush"),
            ("--accent", "AccentBrush"), ("--accent-text", "AccentTextBrush"), ("--accent-subtle", "AccentSubtleBrush"),
            ("--success", "SuccessBrush"), ("--warning", "WarningBrush"), ("--danger", "DangerBrush"),
            ("--hover", "HoverBrush"), ("--pressed", "PressedBrush"),
        ];

        var css = new System.Text.StringBuilder("html:root{color-scheme:")
            .Append(IsDark ? "dark" : "light").Append(';');
        foreach ((string variable, string key) in map)
            css.Append(variable).Append(':').Append(Css(Brushes[key].Color)).Append(';');
        return css.Append('}').ToString();
    }

    private static bool SystemUsesLightTheme()
    {
        if (ForcedDarkMode is bool forcedDark)
            return !forcedDark;

        try
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
            return key?.GetValue("AppsUseLightTheme") is int value && value != 0;
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or System.IO.IOException)
        {
            return false;
        }
    }

    private static Color Parse(string hex) => (Color)ColorConverter.ConvertFromString(hex);
}