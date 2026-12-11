using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Gallery.Controls;

/// <summary>Keeps the position and measured height of each deferred example independently.</summary>
internal sealed class GalleryExampleList : StackPanel
{
    private readonly List<Slot> slots = [];
    private IScrollAnchorProvider? anchors;

    protected override Type StyleKeyOverride => typeof(StackPanel);

    public GalleryExampleList()
    {
        Spacing = 12;
        EffectiveViewportChanged += UpdateViewport;
    }

    internal void AddSection(string name, Control heading, GalleryExampleSection section, double initialCardHeight, ExampleCard? leadingExample = null)
    {
        // The section owns its cards' data context and resources even when their visuals are offscreen.
        LogicalChildren.Add(section);
        heading.Name = name;
        Children.Add(heading);
        if (leadingExample is not null) Children.Add(leadingExample);
        foreach (var template in section.Examples)
        {
            if (slots.Count > 0) slots[^1].Margin = new Thickness(0, 0, 0, 8);
            var slot = new Slot(name, template, section, initialCardHeight);
            slots.Add(slot);
            Children.Add(slot);
        }
    }

    internal bool RevealSection(string section, string? name, bool showCode)
    {
        var slot = slots.FirstOrDefault(slot => slot.Section == section && slot.ExampleName == name);
        Control? target = slot ?? Children.FirstOrDefault(child => child.Name == section);
        if (target is null) return false;

        if (slot is not null)
        {
            slot.Mount();
            if (showCode) slot.Card?.ShowAxaml();
        }
        if (this.FindAncestorOfType<GalleryPageScrollViewer>() is { } scroll)
        {
            UpdateLayout();
            if (target.TranslatePoint(default, scroll) is { } position)
                scroll.Offset += new Vector(0, position.Y - 20);

            // Realize and measure neighboring cards before checking the destination's final position.
            UpdateLayout();
            target.BringIntoView(new Rect(0, 0, target.Bounds.Width, 48));
        }
        return true;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (anchors is not null)
        {
            foreach (var slot in slots) anchors.UnregisterAnchorCandidate(slot);
            anchors = null;
        }
        base.OnDetachedFromVisualTree(e);
    }

    private void UpdateViewport(object? sender, EffectiveViewportChangedEventArgs e)
    {
        var viewport = e.EffectiveViewport;
        if (viewport.Height <= 0 || !double.IsFinite(viewport.Top) || !double.IsFinite(viewport.Bottom)) return;

        if (anchors is null && this.FindAncestorOfType<IScrollAnchorProvider>() is { } provider)
        {
            anchors = provider;
            foreach (var slot in slots) provider.RegisterAnchorCandidate(slot);
        }

        double ahead = viewport.Height * .5;
        double retained = viewport.Height;
        foreach (var slot in slots)
        {
            if (slot.Bounds.Bottom >= viewport.Top - ahead && slot.Bounds.Top <= viewport.Bottom + ahead)
                slot.Mount();
            else if (slot.Bounds.Bottom < viewport.Top - retained || slot.Bounds.Top > viewport.Bottom + retained)
                slot.Unmount();
        }
    }

    private sealed class Slot(string section, GalleryExampleTemplate template, GalleryExampleSection owner,
        double initialHeight) : Control
    {
        private double height = initialHeight;
        internal string Section => section;
        internal string ExampleName => template.Name;
        internal ExampleCard? Card { get; private set; }

        internal void Mount()
        {
            if (VisualChildren.Count > 0) return;
            if (Card is null)
            {
                Card = template.CreateCard();
                owner.AttachExample(Card);
            }
            VisualChildren.Add(Card);
            InvalidateMeasure();
        }

        internal void Unmount()
        {
            if (VisualChildren.Count == 0 || Card!.IsKeyboardFocusWithin) return;
            VisualChildren.Clear();
            InvalidateMeasure();
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            if (VisualChildren.Count > 0)
            {
                Card!.Measure(availableSize);
                height = Card.DesiredSize.Height;
                return Card.DesiredSize;
            }
            return new Size(0, height);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            if (VisualChildren.Count > 0) Card!.Arrange(new Rect(finalSize));
            return finalSize;
        }
    }
}
