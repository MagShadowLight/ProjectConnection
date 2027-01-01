using System.Globalization;
using ProjectConnection.Presentation;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class ThemePreferenceTests
{
    [Test]
    public async Task SelectedTheme_WhenSavedThemeIsSupported_ReloadsTheSavedValue()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            Theme = "dark"
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        (await model.SelectedThemeId).Should().Be("dark");
    }

    [Test]
    public async Task SelectedTheme_WhenSavedThemeIsUnsupported_FallsBackToSystem()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            Theme = "unsupported"
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        (await model.SelectedThemeId).Should().Be("system");
    }
}