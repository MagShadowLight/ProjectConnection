using System.ComponentModel.DataAnnotations.Schema;
using ProjectConnection.Storage.Interfaces;

namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represents a button action in the system.
/// </summary>
public abstract class ButtonAction
{
    /// <summary>
    /// A unique identifier for the button action.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference identifier of the button.
    /// </summary>
    [ForeignKey(nameof(Button))]
    public Guid ButtonId { get; set; } = Guid.Empty;
    /// <summary>
    /// The button associated with the action.
    /// </summary>
    public Button Button { get; set; } = default!;
    /// <summary>
    /// The order of the button action.
    /// </summary>
    public int Order { get; set; } = 0;
}
