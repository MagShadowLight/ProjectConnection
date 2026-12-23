namespace ProjectConnection.Storage.Models;

/// <summary>
/// A place to grab photos in a button.
/// </summary>
public sealed class Photo
{
    /// <summary>
    /// The unique identifier of the photo.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The file path of the photo.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;
}
