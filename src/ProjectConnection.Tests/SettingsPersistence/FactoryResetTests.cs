using System.Globalization;
using FluentAssertions.Execution;
using ProjectConnection.Presentation;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class FactoryResetTests
{
    [Test]
    public async Task FactoryResetDefaults_ResetsPreferencesAndPreservesProfileAndHomePageIds()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var homePageId = Guid.NewGuid();
        var profile = new Profile
        {
            Id = Guid.NewGuid(),
            HomePageId = homePageId,
            AccentColor = "#123456",
            FontFamilyId = "geomini",
            FontScalePercent = 120,
            AgeGroup = "Child",
            DrawerOpenDirection = 1,
            Theme = "dark",
            Language = "fr"
        };
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(profile);

        FactoryResetDefaults.Apply(profile);
        await store.SaveAsync(profile);
        var restoredProfile = await store.LoadAsync();

        using (new AssertionScope())
        {
            restoredProfile!.Id.Should().Be(profile.Id);
            restoredProfile.HomePageId.Should().Be(homePageId);
            restoredProfile.AccentColor.Should().Be(FactoryResetDefaults.AccentColor);
            restoredProfile.FontFamilyId.Should().Be(FactoryResetDefaults.FontFamilyId);
            restoredProfile.FontScalePercent.Should().Be(FactoryResetDefaults.FontScalePercent);
            restoredProfile.AgeGroup.Should().Be(Profile.DefaultAgeGroup);
            restoredProfile.DrawerOpenDirection.Should().Be(FactoryResetDefaults.DrawerOpenDirection);
            restoredProfile.Theme.Should().Be(FactoryResetDefaults.Theme);
            restoredProfile.Language.Should().Be(FactoryResetDefaults.Language);
        }
    }

    [Test]
    public async Task ResetFactorySetting_WhenConfirmationIsDeclined_LeavesProfileUnchanged()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var originalProfile = new Profile
        {
            Id = Guid.NewGuid(),
            AccentColor = "#123456",
            FontFamilyId = "geomini",
            FontScalePercent = 120,
            Theme = "dark",
            Language = "fr"
        };
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(originalProfile);
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        await model.ResetFactorySetting(CancellationToken.None);

        var profile = await store.LoadAsync();
        using (new AssertionScope())
        {
            profile!.AccentColor.Should().Be(originalProfile.AccentColor);
            profile.FontFamilyId.Should().Be(originalProfile.FontFamilyId);
            profile.FontScalePercent.Should().Be(originalProfile.FontScalePercent);
            profile.Theme.Should().Be(originalProfile.Theme);
            profile.Language.Should().Be(originalProfile.Language);
            (await model.SettingMessage).Should().BeEmpty();
        }
    }

    [Test]
    public async Task ResetFactorySetting_WhenProfileIsMissing_ShowsFailureMessage()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization, confirmFactoryReset: true);

        await model.ResetFactorySetting(CancellationToken.None);

        (await model.SettingMessage).Should().Be(
            "Factory settings could not be reset because the profile could not be loaded.");
    }

    [Test]
    public async Task ResetFactorySetting_WhenOperationFails_ShowsFailureMessage()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(
            localization,
            confirmFactoryReset: true,
            confirmationException: new InvalidOperationException("Dialog failed"));

        await model.ResetFactorySetting(CancellationToken.None);

        (await model.SettingMessage).Should().Be("Factory settings could not be reset. Please try again.");
    }

    [Test]
    public async Task ResetFactorySetting_WhenCanceled_ReportsCancellationAndPropagatesIt()
    {
        // Junie-generated test: MagShadowLight should review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var originalProfile = new Profile
        {
            Id = Guid.NewGuid(),
            AccentColor = "#123456",
            FontFamilyId = "geomini",
            FontScalePercent = 120,
            Theme = "dark"
        };
        var store = new JsonStore<Profile>("profile.json");
        await store.SaveAsync(originalProfile);
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization, confirmFactoryReset: true);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var act = () => model.ResetFactorySetting(cancellation.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        (await model.SettingMessage).Should().Be("Factory reset was canceled.");
        var profile = await store.LoadAsync();
        profile!.AccentColor.Should().Be(originalProfile.AccentColor);
        profile.FontFamilyId.Should().Be(originalProfile.FontFamilyId);
        profile.FontScalePercent.Should().Be(originalProfile.FontScalePercent);
        profile.Theme.Should().Be(originalProfile.Theme);
    }
}