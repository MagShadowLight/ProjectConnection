using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectConnection.Storage.Models;

/// <summary>
/// A profile represents a user's settings and pages.
/// </summary>
public class Profile
{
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
}
