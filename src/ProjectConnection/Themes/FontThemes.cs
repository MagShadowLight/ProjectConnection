namespace ProjectConnection.Themes;

public partial record FontChoice(string Id, string Label, string Family);
public sealed record FontScaleChoice(int Percent, string Label);

public class FontThemes
{
    public static readonly ImmutableList<FontChoice> FontOptions = ImmutableList.Create(
        new FontChoice("roboto", "Roboto", "Roboto"),
        new FontChoice("archivo", "Archivo", "ms-appx:///Assets/Fonts/Archivo/Archivo-VariableFont_wdth-wght.ttf#Archivo"),
        new FontChoice("dm-sans", "DM Sans", "ms-appx:///Assets/Fonts/DM_Sans/DMSans-VariableFont_opsz-wght.ttf#DM Sans"),
        new FontChoice("geomini", "Geomini", "ms-appx:///Assets/Fonts/Geomini/Geomini-VariableFont_wght.ttf#Geomini"),
        new FontChoice("google-sans", "Google Sans", "ms-appx:///Assets/Fonts/Google_Sans/GoogleSans-VariableFont_GRAD-opsz-wght.ttf#Google Sans"),
        new FontChoice("google-sans-flex", "Google Sans Flex", "ms-appx:///Assets/Fonts/Google_Sans_Flex/GoogleSansFlex-VariableFont_ROND-opsz-slnt-wdth-wght.ttf#Google Sans Flex"),
        new FontChoice("inter", "Inter", "ms-appx:///Assets/Fonts/Inter/Inter-VariableFont_opsz-wght.ttf#Inter"),
        new FontChoice("nunito", "Nunito", "ms-appx:///Assets/Fonts/Nunito/Nunito-VariableFont_wght.ttf#Nunito"),
        new FontChoice("open-sans", "Open Sans", "ms-appx:///Assets/Fonts/Open_Sans/OpenSans-VariableFont_wdth-wght.ttf#Open Sans"),
        new FontChoice("poppins", "Poppins", "ms-appx:///Assets/Fonts/Poppins/Poppins-Regular.ttf#Poppins"),
        new FontChoice("roboto-mono", "Roboto Mono", "ms-appx:///Assets/Fonts/Roboto_Mono/RobotoMono-VariableFont_wght.ttf#Roboto Mono")
    );
    
    public static readonly ImmutableList<FontScaleChoice> FontScaleOptions = ImmutableList.Create(
        new FontScaleChoice(80, "Smaller"),
        new FontScaleChoice(90, "Small"),
        new FontScaleChoice(100, "Default"),
        new FontScaleChoice(110, "Large"),
        new FontScaleChoice(120, "Larger")
    );

    private static readonly IReadOnlyDictionary<string, double> MaterialFontSizeDefaults = new Dictionary<string, double>
    {
        ["DisplayLargeFontSize"] = 57,
        ["DisplayMediumFontSize"] = 45,
        ["DisplaySmallFontSize"] = 36,
        ["HeadlineLargeFontSize"] = 32,
        ["HeadlineMediumFontSize"] = 28,
        ["HeadlineSmallFontSize"] = 24,
        ["TitleLargeFontSize"] = 22,
        ["TitleMediumFontSize"] = 16,
        ["TitleSmallFontSize"] = 14,
        ["BodyLargeFontSize"] = 16,
        ["BodyMediumFontSize"] = 14,
        ["BodySmallFontSize"] = 12,
        ["LabelLargeFontSize"] = 14,
        ["LabelMediumFontSize"] = 12,
        ["LabelSmallFontSize"] = 11,
        ["LabelExtraSmallFontSize"] = 11,
        ["CaptionLargeFontSize"] = 13,
        ["CaptionMediumFontSize"] = 12,
        ["CaptionSmallFontSize"] = 11
    };


    public const string Default = "default";
    
    public static void Apply(string? id) => ApplyScale(100, id);

    public static void ApplyScale(int percent, string? fontId)
    {
        var fontChoice = FontOptions.FirstOrDefault(font => font.Id == fontId) ?? FontOptions[0];
        var application = Application.Current;
        if (application is null)
            return;

        var theme = application.Resources.MergedDictionaries
            .OfType<MaterialToolkitTheme>()
            .FirstOrDefault();
        if (theme is null)
            return;

        var factor = Math.Clamp(percent, 80, 120) / 100d;
        var overrides = new ResourceDictionary();

        var fontFamily = string.IsNullOrWhiteSpace(fontChoice.Family) || fontChoice.Family == Default
            ? FontOptions[0].Family
            : fontChoice.Family;
        overrides["DefaultFontFamily"] = new FontFamily(fontFamily);
        foreach (var (key, baseSize) in MaterialFontSizeDefaults)
            overrides[key] = baseSize * factor;
        theme.FontOverrideDictionary = overrides;

        // Text that doesn't use a Material style
        FeatureConfiguration.Font.DefaultTextFontFamily = fontFamily;
    }
}
