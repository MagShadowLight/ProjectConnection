using FluentAssertions;
using NUnit.Framework;
using ProjectConnection.Core.Actions;
using ProjectConnection.Storage.Actions;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Tests;

public class ActionDispatcherTests
{
    [Test]
    public void CreatePlan_WhenButtonHasInsertTextAction_UsesButtonText()
    {
        var button = new Button
        {
            Label = "Button label",
            Text = "Button text",
            Actions = new List<ButtonAction>
            {
                new InsertTextAction { Text = "Action text", AddSpace = false }
            }
        };

        var effects = new ActionDispatcher().CreatePlan(button);

        effects.Should().ContainSingle()
            .Which.Should().Be(new AppendTextEffect("Button text", AddSpace: false));
    }

    [Test]
    public void CreatePlan_WhenButtonTextIsNull_UsesEmptyText()
    {
        var button = new Button
        {
            Text = null,
            Actions = new List<ButtonAction>
            {
                new InsertTextAction { AddSpace = false }
            }
        };

        var effects = new ActionDispatcher().CreatePlan(button);

        effects.Should().ContainSingle()
            .Which.Should().Be(new AppendTextEffect(string.Empty, AddSpace: false));
    }

    [Test]
    public void CreatePlan_WhenButtonHasNavigateAction_UsesTargetPageId()
    {
        var targetPageId = Guid.NewGuid();
        var button = new Button
        {
            Actions = new List<ButtonAction>
            {
                new NavigateAction { TargetPageId = targetPageId }
            }
        };

        var effects = new ActionDispatcher().CreatePlan(button);

        effects.Should().ContainSingle()
            .Which.Should().Be(new NavigatePageEffect(targetPageId));
    }
}