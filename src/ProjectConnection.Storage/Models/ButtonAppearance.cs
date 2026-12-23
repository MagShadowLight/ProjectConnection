namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represents the appearance of a button.
/// </summary>
public sealed class ButtonAppearance
{
    /// <summary>
    /// The unique identifier of the button appearance.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The background color of the button.
    /// </summary>
    public string? BackgroundColor { get; set; }
    /// <summary>
    /// The foreground color of the button.
    /// </summary>
    public string? ForegroundColor { get; set; }
    /// <summary>
    /// The border color of the button.
    /// </summary>
    public string? BorderColor { get; set; }
    /// <summary>
    /// The thickness of the border around the button.
    /// </summary>
    public double? BorderThickness { get; set; }
    /// <summary>
    /// The corner radius of the button.
    /// </summary>
    public double? CornerRadius { get; set; }
    /// <summary>
    /// The font size of the button text.
    /// </summary>
    public double? FontSize { get; set; }
}
