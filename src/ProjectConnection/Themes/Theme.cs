namespace ProjectConnection.Themes;

public class ThemeChoice
{
    public static readonly ImmutableList<Theme> Options = ImmutableList.Create(
        new Theme("light", "Light", AppTheme.Light),
        new Theme("dark", "Dark", AppTheme.Dark),
        new Theme("system", "System", AppTheme.System)
    );
}

public sealed record Theme(string Selected, string Name, AppTheme Themes)
{
    public static AppTheme Parse(string? id) => id?.Trim().ToLowerInvariant() switch
    {
        "light" => AppTheme.Light,
        "dark" => AppTheme.Dark,
        _ => AppTheme.System,
    };
}
