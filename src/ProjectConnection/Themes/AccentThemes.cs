using Windows.UI;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Themes;

internal sealed class AccentThemes
{
    private const string PaletteSource = "ms-appx:///Styles/ColorPaletteOverride.xaml";
    private static readonly Color DefaultColor = Color.FromArgb(255, 0x59, 0x46, 0xD2);
    
    public static Color Current { get; private set; } = DefaultColor;

    public static Color Apply(string? hex)
    {
        var colors = SemanticThemeHelper.GetTheme()?.Colors ??
                     throw new InvalidOperationException("Material theme is not loaded. Please restart the app.");

        if (AccentHex.Parse(hex) is var (r, g, b))
        {
            Current = Color.FromArgb(255, r, g, b);
            colors.OverrideSource = null;
            colors.PrimarySeed = Current;
        }
        else
        {
            Current = DefaultColor;
            colors.OverrideSource = PaletteSource;
            colors.PrimarySeed = null;
        }
        
        return Current;
    }
}
