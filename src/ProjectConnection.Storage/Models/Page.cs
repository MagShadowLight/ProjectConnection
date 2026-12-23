using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represents a page within a user interface.
/// </summary>
public class Page
{
    /// <summary>
    /// The unique identifier for the page.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference identifier of the profile that owns the page.
    /// </summary>
    [ForeignKey(nameof(Profile))]
    public Guid? ProfileId { get; set; }
    /// <summary>
    /// The profile that owns the page.
    /// </summary>
    public Profile? Profile { get; set; }
    /// <summary>
    /// The name of the page.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// The buttons on the page.
    /// </summary>
    public IList<Button> Buttons { get; set; } = new List<Button>();
    /// <summary>
    /// The button placements on the page.
    /// </summary>
    public IList<ButtonPlacement> ButtonPlacements { get; set; } = new List<ButtonPlacement>();
}
