using ProjectConnection.Storage.Models;

namespace ProjectConnection.Storage.Actions;

public sealed class NavigateAction : ButtonAction
{
    public Guid TargetPageId { get; set; } = Guid.Empty;
    public Page TargetPage { get; set; } = default!;
}
