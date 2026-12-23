namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represents the geometry of a button.
/// </summary>
public sealed class ButtonGeometry
{
    /// <summary>
    /// The unique identifier of the button geometry.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The left position of the button.
    /// </summary>
    public double Left { get; set; }
    /// <summary>
    /// The top position of the button.
    /// </summary>
    public double Top { get; set; }
    /// <summary>
    /// The width of the button.
    /// </summary>
    public double Width { get; set; }
    /// <summary>
    /// The height of the button.
    /// </summary>
    public double Height { get; set; }
}
