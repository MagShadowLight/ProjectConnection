using System.Globalization;
using ProjectConnection.Presentation;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class AgeGroupPreferenceTests
{
    [Test]
    public async Task SelectedAgeGroup_WhenProfileIsMissing_DefaultsToAdult()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        (await model.SelectedAgeGroup).Should().Be("Adult");
    }

    [Test]
    public async Task SelectedAgeGroup_WhenSavedValueIsNull_DefaultsToAdult()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            AgeGroup = null
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [CultureInfo.GetCultureInfo("en")], CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        (await model.SelectedAgeGroup).Should().Be("Adult");
    }
}