namespace ProjectConnection.Storage.Models;

/// <summary>
/// A versioned edit represents a single edit to a record.
/// </summary>
public sealed class VersionedEdit
{
    /// <summary>
    /// The unique identifier of the versioned edit.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The parent of the edit draft.
    /// </summary>
    public Guid EditDraftId { get; set; } = Guid.Empty;
    /// <summary>
    /// The version of the edit.
    /// </summary>
    public int Version { get; set; }
}
