namespace ProjectConnection.Storage.Models;

/// <summary>
/// A reference to a record.
/// </summary>
public sealed class Record
{
    /// <summary>
    /// The unique identifier of the record.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The type of the record.
    /// </summary>
    public string RecordType { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
}
