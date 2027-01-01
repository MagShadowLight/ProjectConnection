using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectConnection.Storage.Models;

/// <summary>
/// A profile represents a user's settings and pages.
/// </summary>
public class Profile
{
    public const string DefaultAgeGroup = "Adult";
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// A reference identifier of the home page.
    /// </summary>
    public Guid? HomePageId { get; set; }
    /// <summary>
    /// The direction of the drawer.
    /// </summary>
    public int? DrawerOpenDirection { get; set; }
    /// <summary>
    /// The accent color of the interface.
    /// </summary>
    public string? AccentColor { get; set; }
    public string? FontFamilyId { get; set; }
    public int? FontScalePercent { get; set; }
    public string? Theme { get; set; } = "system";
    public string? Language { get; set; } = "en";
    public string? AgeGroup { get; set; } = DefaultAgeGroup;
}
