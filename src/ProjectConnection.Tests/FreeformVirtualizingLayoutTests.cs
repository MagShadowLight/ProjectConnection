using ProjectConnection.Presentation;
using Windows.Foundation;

namespace ProjectConnection.Tests;

public class FreeformVirtualizingLayoutTests
{
    [TestCase(10d, 10d, 20d, 20d, 15d, 15d, 20d, 20d, true)]
    [TestCase(10d, 10d, 20d, 20d, 30d, 10d, 10d, 20d, false)]
    [TestCase(-10d, 10d, 20d, 20d, 0d, 10d, 10d, 20d, true)]
    public void IsItemVisible_UsesViewportIntersection(
        double itemLeft,
        double itemTop,
        double itemWidth,
        double itemHeight,
        double viewportLeft,
        double viewportTop,
        double viewportWidth,
        double viewportHeight,
        bool expected)
    {
        var itemBounds = new Rect(itemLeft, itemTop, itemWidth, itemHeight);
        var viewport = new Rect(viewportLeft, viewportTop, viewportWidth, viewportHeight);

        FreeformVirtualizingLayout.IsItemVisible(itemBounds, viewport).Should().Be(expected);
    }
}