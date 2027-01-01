using System.Xml.Linq;
using Windows.UI;
using ProjectConnection.Presentation;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;

namespace ProjectConnection.Tests;

[NonParallelizable]
public class AccentColorPreferenceTests
{
    [Test]
    public async Task AccentColor_WhenNoSavedColorExists_UsesTheDefinedDefault()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [System.Globalization.CultureInfo.GetCultureInfo("en")],
            System.Globalization.CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var color = await model.AccentColor;

        color.Should().Be(Color.FromArgb(255, 0x59, 0x46, 0xD2));
    }

    [Test]
    public async Task AccentColor_WhenSavedColorIsValid_LoadsTheSavedColor()
    {
        // Junie-generated test: please review this test before relying on it.
        using var appData = new TemporaryPreferenceAppData();
        await new JsonStore<Profile>("profile.json").SaveAsync(new Profile
        {
            Id = Guid.NewGuid(),
            AccentColor = "#123456"
        });
        var localization = PreferenceTestFactory.CreateLocalizationService(
            [System.Globalization.CultureInfo.GetCultureInfo("en")],
            System.Globalization.CultureInfo.GetCultureInfo("en"), out _);
        var model = PreferenceTestFactory.CreateMainModel(localization);

        var color = await model.AccentColor;

        color.Should().Be(Color.FromArgb(255, 0x12, 0x34, 0x56));
    }

    [Test]
    public void AccentColorSelector_WhenResetIsChosen_UsesTheDefinedDefaultValue()
    {
        // Junie-generated test: please review this test before relying on it.
        var selectorPath = Path.Combine(
            TestProjectPaths.ProjectRoot, "ProjectConnection", "Components", "AccentColorSelector.xaml");
        var document = XDocument.Load(selectorPath);
        var resetButton = document.Descendants()
            .Single(element => element.Name.LocalName == "Button" &&
                               (string?)element.Attribute("Content") == "Reset");

        resetButton.Attribute("CommandParameter")!.Value.Should().Be("#5946d2");
    }
}