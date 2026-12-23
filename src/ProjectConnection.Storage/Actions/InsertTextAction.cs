using ProjectConnection.Storage.Models;

namespace ProjectConnection.Storage.Actions;

public sealed class InsertTextAction : ButtonAction
{
    public string Text { get; set; } = string.Empty;
    public bool AddSpace { get; set; } = true;
}
