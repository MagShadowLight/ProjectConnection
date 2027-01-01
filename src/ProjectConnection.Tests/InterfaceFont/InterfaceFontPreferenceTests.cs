using System.Globalization;
using ProjectConnection.Presentation;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;
using ProjectConnection.Themes;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class InterfaceFontPreferenceTests
{
    [Test]
    public async Task SelectedFont_WhenSavedFontIdIsUnknown_FallsBackToASupportedFont()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            FontFamilyId = "not-a-supported-font"
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var selectedFont = await model.SelectedFont;

        FontThemes.FontOptions.Should().Contain(font => font.Id == selectedFont!.Id);
    }

    [Test]
    public async Task SetFont_WhenSavedIdResolvesToDefault_DoesNotPersistFallbackOrShowChangeMessage()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        const string unsupportedFontId = "not-a-supported-font";
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(new Profile { Id = Guid.NewGuid(), FontFamilyId = unsupportedFontId });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        await model.SetFont(FontThemes.FontOptions[0], CancellationToken.None);

        (await store.LoadAsync())!.FontFamilyId.Should().Be(unsupportedFontId);
        (await model.SettingMessage).Should().BeEmpty();
    }

    [Test]
    public async Task SelectedFont_WhenProfileHasNoFontId_UsesRobotoWithoutSavingDuringInitialization()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var profile = new Profile { Id = Guid.NewGuid() };
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(profile);
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var selectedFont = await model.SelectedFont;
        var restoredProfile = await store.LoadAsync();

        selectedFont!.Id.Should().Be("roboto");
        restoredProfile!.FontFamilyId.Should().BeNull();
    }

    [Test]
    public async Task SetFont_WhenProfileHasNoFontId_SavesSelectedFont()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(new Profile { Id = Guid.NewGuid() });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);
        var selectedFont = FontThemes.FontOptions.Single(font => font.Id == "geomini");

        await model.SetFont(selectedFont, CancellationToken.None);

        (await store.LoadAsync())!.FontFamilyId.Should().Be(selectedFont.Id);
    }

    [Test]
    public void FontOptions_WhenUsingPackagedFontFiles_ResolveToExistingAssets()
    {
        // Junie-generated test: please review this test before relying on it.
        var projectRoot = TestProjectPaths.ProjectRoot;

        foreach (var font in FontThemes.FontOptions.Where(font => font.Family.StartsWith("ms-appx:///", StringComparison.Ordinal)))
        {
            var relativePath = font.Family["ms-appx:///".Length..].Split('#')[0]
                .Replace('/', Path.DirectorySeparatorChar);

            File.Exists(Path.Combine(projectRoot, "ProjectConnection", relativePath))
                .Should().BeTrue($"the {font.Label} asset should exist");
        }
    }
}