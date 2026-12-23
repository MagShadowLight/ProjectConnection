using ProjectConnection.Storage.Actions;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Core.Actions;

public abstract record ButtonEffect;
public sealed record AppendTextEffect(string Text, bool AddSpace) : ButtonEffect;
public sealed record NavigatePageEffect(Guid PageId) : ButtonEffect;

public sealed class ActionDispatcher
{
    public IReadOnlyList<ButtonEffect> CreatePlan(Button button)
    {
        var actions = button.Actions?.OrderBy(action => action.Order).ToArray()
                      ?? Array.Empty<ButtonAction>();

        if (actions.Length == 0)
        {
            return new ButtonEffect[]
            {
                new AppendTextEffect(button.Label, AddSpace: true)
            };
        }

        ButtonEffect Map(ButtonAction action) => action switch
        {
            InsertTextAction insert => new AppendTextEffect(button.Text ?? string.Empty, insert.AddSpace),
            NavigateAction navigate => new NavigatePageEffect(navigate.TargetPageId),
            _ => throw new NotSupportedException(
                $"Unsupported button action: {action.GetType().Name}")
        };

        return actions.Select(Map).ToArray();
    }
}
