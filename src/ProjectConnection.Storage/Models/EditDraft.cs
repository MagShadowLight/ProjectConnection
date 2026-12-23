using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represents an edit draft for a target record.
/// </summary>
public class EditDraft
{
    /// <summary>
    /// The unique identifier for the edit draft.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference identifier of the target record.
    /// </summary>
    [ForeignKey(nameof(Target))]
    public Guid TargetId { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference to the target record.
    /// </summary>
    public Record Target { get; set; } = default!;
    /// <summary>
    /// The list of pending edits for the edit draft.
    /// </summary>
    public IList<VersionedEdit> PendingEdits { get; set; } = new List<VersionedEdit>();
    /// <summary>
    /// The reference identifier for the draft recovery metadata.
    /// </summary>
    [ForeignKey(nameof(RecoveryMetadata))]
    public Guid RecoveryMetadataId { get; set; } = Guid.Empty;
    /// <summary>
    /// The reference to the draft recovery metadata.
    /// </summary>
    public DraftRecoveryMetadata RecoveryMetadata { get; set; } = new();
}
