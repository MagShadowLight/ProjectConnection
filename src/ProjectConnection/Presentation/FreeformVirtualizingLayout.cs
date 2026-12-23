using ProjectConnection.Storage.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace ProjectConnection.Presentation;

public sealed class FreeformVirtualizingLayout : VirtualizingLayout
{
    public static bool IsItemVisible(Rect itemBounds, Rect viewport) =>
        itemBounds.X < viewport.X + viewport.Width &&
        itemBounds.X + itemBounds.Width > viewport.X &&
        itemBounds.Y < viewport.Y + viewport.Height &&
        itemBounds.Y + itemBounds.Height > viewport.Y;

    protected override void InitializeForContextCore(VirtualizingLayoutContext context)
    {
        context.LayoutState = new LayoutState();
    }

    protected override void UninitializeForContextCore(VirtualizingLayoutContext context)
    {
        context.LayoutState = null;
    }

    protected override Size MeasureOverride(VirtualizingLayoutContext context, Size availableSize)
    {
        var state = (LayoutState)context.LayoutState;
        state.Items.Clear();
        state.VisibleItems.Clear();
        state.VisibleIndices.Clear();

        var minLeft = 0d;
        var minTop = 0d;
        var maxRight = 0d;
        var maxBottom = 0d;

        for (var index = 0; index < context.ItemCount; index++)
        {
            if (context.GetItemAt(index) is not ButtonPlacement { Geometry: { } geometry } ||
                !double.IsFinite(geometry.Left) ||
                !double.IsFinite(geometry.Top) ||
                !double.IsFinite(geometry.Width) ||
                !double.IsFinite(geometry.Height) ||
                geometry.Width <= 0 ||
                geometry.Height <= 0)
            {
                continue;
            }

            state.Items.Add((index, geometry.Left, geometry.Top, geometry.Width, geometry.Height));
            minLeft = Math.Min(minLeft, geometry.Left);
            minTop = Math.Min(minTop, geometry.Top);
            maxRight = Math.Max(maxRight, geometry.Left + geometry.Width);
            maxBottom = Math.Max(maxBottom, geometry.Top + geometry.Height);
        }

        state.OffsetX = -minLeft;
        state.OffsetY = -minTop;

        var viewport = context.RealizationRect;
        foreach (var item in state.Items)
        {
            var bounds = new Rect(
                item.Left + state.OffsetX,
                item.Top + state.OffsetY,
                item.Width,
                item.Height);

            if (!IsItemVisible(bounds, viewport))
            {
                continue;
            }

            state.VisibleItems.Add((item.Index, item.Width, item.Height, bounds));
            state.VisibleIndices.Add(item.Index);
        }

        foreach (var (index, element, _) in state.RealizedItems)
        {
            if (!state.VisibleIndices.Contains(index))
            {
                context.RecycleElement(element);
            }
        }

        state.RealizedItems.Clear();
        foreach (var item in state.VisibleItems)
        {
            var element = context.GetOrCreateElementAt(item.Index);
            element.Measure(new Size(item.Width, item.Height));
            state.RealizedItems.Add((item.Index, element, item.Bounds));
        }

        var width = maxRight - minLeft;
        var height = maxBottom - minTop;
        if (double.IsFinite(availableSize.Width))
        {
            width = Math.Max(width, availableSize.Width);
        }

        if (double.IsFinite(availableSize.Height))
        {
            height = Math.Max(height, availableSize.Height);
        }

        return new Size(width, height);
    }

    protected override Size ArrangeOverride(VirtualizingLayoutContext context, Size finalSize)
    {
        var state = (LayoutState)context.LayoutState;
        foreach (var (_, element, bounds) in state.RealizedItems)
        {
            element.Arrange(bounds);
        }

        return finalSize;
    }

    private sealed class LayoutState
    {
        public List<(int Index, double Left, double Top, double Width, double Height)> Items { get; } = [];

        public List<(int Index, UIElement Element, Rect Bounds)> RealizedItems { get; } = [];

        public List<(int Index, double Width, double Height, Rect Bounds)> VisibleItems { get; } = [];

        public HashSet<int> VisibleIndices { get; } = [];

        public double OffsetX { get; set; }

        public double OffsetY { get; set; }
    }
}