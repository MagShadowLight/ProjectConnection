using ProjectConnection.Storage.Models;

namespace ProjectConnection.Presentation;

public static class FactoryResetDefaults
{
    public const string AccentColor = "#5946d2";
    public const string FontFamilyId = "roboto";
    public const int FontScalePercent = 100;
    public const int DrawerOpenDirection = 0;
    public const string Theme = "system";
    public const string Language = "en";

    public static void Apply(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        profile.AccentColor = AccentColor;
        profile.FontFamilyId = FontFamilyId;
        profile.FontScalePercent = FontScalePercent;
        profile.AgeGroup = Profile.DefaultAgeGroup;
        profile.DrawerOpenDirection = DrawerOpenDirection;
        profile.Theme = Theme;
        profile.Language = Language;
    }
}