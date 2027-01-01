using System.Globalization;
using ProjectConnection.Presentation;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class LanguagePreferenceTests
{
    private static readonly CultureInfo[] SupportedCultures =
    [
        CultureInfo.GetCultureInfo("en"),
        CultureInfo.GetCultureInfo("es"),
        CultureInfo.GetCultureInfo("fr"),
        CultureInfo.GetCultureInfo("pt-BR")
    ];

    [Test]
    public async Task SelectedLanguage_WhenSavedValueIsUnsupported_UsesCurrentSupportedCulture()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            Language = "unsupported"
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            SupportedCultures, CultureInfo.GetCultureInfo("fr"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        (await model.SelectedLanguage).Should().Be("fr");
    }

    [Test]
    public async Task SetLanguage_WhenLanguageIsNullAndCurrentCultureIsNotEnglish_EnglishInitializationDoesNotSaveOrShowMessage()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var profile = new Profile { Id = Guid.NewGuid(), Language = null };
        await new JsonStore<Profile>("profile.json").SaveAsync(profile);
        var localization = PreferenceTestFactory.CreateLocalizationService(
            SupportedCultures, CultureInfo.GetCultureInfo("fr"), out var localizationProxy);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        (await model.SelectedLanguage).Should().Be("en");
        await model.SetLanguage(CultureInfo.GetCultureInfo("en"), CancellationToken.None);

        (await model.SettingMessage).Should().BeEmpty();
        (await new JsonStore<Profile>("profile.json").LoadAsync())!.Language.Should().BeNull();
        localizationProxy.AppliedCulture.Should().BeNull();
    }

    [Test]
    public async Task SetLanguage_WhenLanguageIsNullAndUserChoosesDifferentCulture_PersistsAndAppliesCulture()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            Language = null
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            SupportedCultures, CultureInfo.GetCultureInfo("fr"), out var localizationProxy);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        (await model.SelectedLanguage).Should().Be("en");
        await model.SetLanguage(CultureInfo.GetCultureInfo("es"), CancellationToken.None);

        (await new JsonStore<Profile>("profile.json").LoadAsync())!.Language.Should().Be("es");
        localizationProxy.AppliedCulture!.Name.Should().Be("es");
        (await model.SettingMessage).Should().Be("Language saved. Restart the app to apply it.");
    }

    [Test]
    public async Task SetLanguage_WhenSavedValueIsUnsupportedAndSelectionMatchesFallback_DoesNotSaveOrShowMessage()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var profile = new Profile { Id = Guid.NewGuid(), Language = "unsupported" };
        await new JsonStore<Profile>("profile.json").SaveAsync(profile);
        var localization = PreferenceTestFactory.CreateLocalizationService(
            SupportedCultures, CultureInfo.GetCultureInfo("fr"), out var localizationProxy);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var fallback = await model.SelectedLanguage;
        fallback.Should().Be("fr");
        await model.SetLanguage(CultureInfo.GetCultureInfo(fallback!), CancellationToken.None);

        (await model.SettingMessage).Should().BeEmpty();
        (await new JsonStore<Profile>("profile.json").LoadAsync())!.Language.Should().Be("unsupported");
        localizationProxy.AppliedCulture.Should().BeNull();
    }

    [Test]
    public async Task SetLanguage_WhenSelectionChanges_PersistsAndAppliesCulture()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            Language = "en"
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            SupportedCultures, CultureInfo.GetCultureInfo("en"), out var localizationProxy);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        await model.SetLanguage(CultureInfo.GetCultureInfo("es"), CancellationToken.None);

        (await new JsonStore<Profile>("profile.json").LoadAsync())!.Language.Should().Be("es");
        localizationProxy.AppliedCulture!.Name.Should().Be("es");
        (await model.SettingMessage).Should().Be("Language saved. Restart the app to apply it.");
    }

    [Test]
    public void SettingsResources_ContainRequiredKeysForEverySupportedCulture()
    {
        // Junie-generated test: please review this test before relying on it.
        var englishResourcePath = Path.Combine(
            TestProjectPaths.ProjectRoot, "ProjectConnection", "Strings", "en", "Resources.resw");
        var requiredKeys = System.Xml.Linq.XDocument.Load(englishResourcePath)
            .Root!.Elements("data")
            .Select(element => (string)element.Attribute("name")!)
            .Where(key => key != "ApplicationName");
        var cultures = new[] { "en", "es", "fr", "pt-BR" };

        foreach (var culture in cultures)
        {
            var resourcePath = Path.Combine(
                TestProjectPaths.ProjectRoot, "ProjectConnection", "Strings", culture, "Resources.resw");
            var resource = System.Xml.Linq.XDocument.Load(resourcePath);
            var entries = resource.Root!.Elements("data")
                .ToDictionary(element => (string)element.Attribute("name")!, element => (string?)element.Element("value"));

            foreach (var key in requiredKeys)
            {
                entries.Should().ContainKey(key, $"{culture} must define {key}");
                entries[key].Should().NotBeNullOrWhiteSpace($"{culture} must define {key}");
            }
        }
    }
}