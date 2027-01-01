using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class ProfileSettingsPersistenceTests
{
    [Test]
    public async Task ProfileStore_WhenPreferencesAreSaved_LoadsThemFromANewStoreInstance()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var profile = new Profile
        {
            Id = Guid.NewGuid(),
            AccentColor = "#123456",
            FontFamilyId = "inter",
            FontScalePercent = 110,
            Theme = "dark",
            Language = "fr"
        };

        await new JsonStore<Profile>("profile.json").SaveAsync(profile);
        var restored = await new JsonStore<Profile>("profile.json").LoadAsync();

        restored.Should().NotBeNull();
        restored!.Id.Should().Be(profile.Id);
        restored.AccentColor.Should().Be(profile.AccentColor);
        restored.FontFamilyId.Should().Be(profile.FontFamilyId);
        restored.FontScalePercent.Should().Be(profile.FontScalePercent);
        restored.Theme.Should().Be(profile.Theme);
        restored.Language.Should().Be(profile.Language);
    }

    [Test]
    public async Task ProfileStore_WhenProfileFileIsMissing_ReturnsNull()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();

        var restored = await new JsonStore<Profile>("profile.json").LoadAsync();

        restored.Should().BeNull();
    }
}