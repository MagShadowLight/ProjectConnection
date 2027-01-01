using System.Globalization;
using ProjectConnection.Presentation;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class InterfaceFontSizePreferenceTests
{
    [Test]
    public async Task SelectedFontScale_WhenInitializedFromSavedValue_ReloadsWithoutAChangeMessage()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            FontScalePercent = 120
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var selectedScale = await model.SelectedFontScale;
        var message = await model.SettingMessage;

        selectedScale!.Percent.Should().Be(120);
        message.Should().BeEmpty();
    }

    [Test]
    public async Task SelectedFontScale_WhenSavedValueIsMissing_DefaultsTo100WithoutAChangeMessage()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(new Profile { Id = Guid.NewGuid() });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var selectedScale = await model.SelectedFontScale;
        var message = await model.SettingMessage;
        var profile = await store.LoadAsync();

        selectedScale!.Percent.Should().Be(100);
        message.Should().BeEmpty();
        profile!.FontScalePercent.Should().BeNull();
    }

    [Test]
    public async Task SelectedFontScale_WhenSavedValueIsUnsupported_DefaultsTo100()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            FontScalePercent = 101
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var selectedScale = await model.SelectedFontScale;
        var message = await model.SettingMessage;
        var profile = await store.LoadAsync();

        selectedScale!.Percent.Should().Be(100);
        message.Should().BeEmpty();
        profile!.FontScalePercent.Should().Be(101);
    }
}