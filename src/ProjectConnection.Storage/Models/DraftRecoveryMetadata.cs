namespace ProjectConnection.Storage.Models;

/// <summary>
/// Represents metadata for recovering drafts.
/// </summary>
public sealed class DraftRecoveryMetadata
{
    /// <summary>
    /// The unique identifier for the draft recovery metadata.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
}
