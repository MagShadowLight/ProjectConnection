using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represents the placement of a button within a layout.
/// </summary>
public sealed class ButtonPlacement
{
    /// <summary>
    /// The unique identifier of the button placement.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference to the page that contains the button.
    /// </summary>
    [ForeignKey(nameof(Page))]
    public Guid? PageId { get; set; }
    /// <summary>
    /// The page that contains the button.
    /// </summary>
    public Page? Page { get; set; }
    /// <summary>
    /// The reference identifier of the button.
    /// </summary>
    [ForeignKey(nameof(Button))]
    public Guid ButtonId { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference to the button.
    /// </summary>
    public Button Button { get; set; } = default!;
    /// <summary>
    /// The reference identifier of the button geometry.
    /// </summary>
    [ForeignKey(nameof(Geometry))]
    public Guid GeometryId { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference to the button geometry.
    /// </summary>
    public ButtonGeometry Geometry { get; set; } = new();
}
