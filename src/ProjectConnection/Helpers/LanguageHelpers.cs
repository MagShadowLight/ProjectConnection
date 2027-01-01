using System.Globalization;

namespace ProjectConnection.Helpers;

public class LanguageHelpers(ILocalizationService localization)
{
    public CultureInfo ResolveLanguage(string? preferredName)
    {
        var supported = localization.SupportedCultures;
        var language = supported.FirstOrDefault(culture =>
            string.Equals(culture.Name, preferredName, StringComparison.OrdinalIgnoreCase));

        if (language is null && preferredName is not null)
            language = supported.FirstOrDefault(culture =>
                string.Equals(culture.Name, localization.CurrentCulture.Name,
                    StringComparison.OrdinalIgnoreCase));

        return language
               ?? supported.FirstOrDefault(culture =>
                   string.Equals(culture.Name, "en", StringComparison.OrdinalIgnoreCase))
               ?? supported.FirstOrDefault()
               ?? throw new InvalidOperationException("No supported cultures are configured.");
    }
}
