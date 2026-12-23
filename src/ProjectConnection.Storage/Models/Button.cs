using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represent a button on a page.
/// </summary>
public class Button
{
    /// <summary>
    /// The unique identifier of the button.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The label of the button.
    /// </summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>
    /// The text of the button.
    /// </summary>
    public string? Text { get; set; } = string.Empty;
    /// <summary>
    /// The reference identifier of the button appearance.
    /// </summary>
    [ForeignKey(nameof(Appearance))]
    public Guid? AppearanceId { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference of the button appearance.
    /// </summary>
    public ButtonAppearance? Appearance { get; set; } = new();
    /// <summary>
    /// The actions associated with the button.
    /// </summary>
    public IList<ButtonAction>? Actions { get; set; } = new List<ButtonAction>();
    /// <summary>
    /// Indicates whether the button has a photo associated with it.
    /// </summary>
    public bool HasPhoto { get; set; } = false;
    /// <summary>
    /// The reference identifier of the photo associated with the button.
    /// </summary>
    [ForeignKey(nameof(Photo))]
    public Guid? PhotoId { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference of the photo associated with the button.
    /// </summary>
    public Photo? Photo { get; set; }
    /// <summary>
    /// The reference identifier of the page that contains the button.
    /// </summary>
    [ForeignKey(nameof(Page))]
    public Guid? PageId { get; set; } = Guid.Empty;
    // /// <summary>
    // /// The reference of the page that contains the button.
    // /// </summary>
    public Page? Page { get; set; }
}
