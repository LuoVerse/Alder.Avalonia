using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Alder.Avalonia.Gallery.Controls;

/// <summary>Reserves scroll space for home sections and builds each one as it approaches the viewport.</summary>
internal sealed class GallerySectionStack : StackPanel
{
    protected override Type StyleKeyOverride => typeof(StackPanel);

    public void AddSection(Func<Control> build, double wideHeight, double singleColumnHeight) =>
        Children.Add(new DeferredSection(build, wideHeight, singleColumnHeight));

    private sealed class DeferredSection : Decorator
    {
        private Func<Control>? build;
        private readonly double wideHeight;
        private readonly double singleColumnHeight;

        public DeferredSection(Func<Control> build, double wideHeight, double singleColumnHeight)
        {
            this.build = build;
            this.wideHeight = wideHeight;
            this.singleColumnHeight = singleColumnHeight;
            EffectiveViewportChanged += OnViewportChanged;
        }

        protected override Size MeasureOverride(Size availableSize) => Child is null
            ? new Size(0, availableSize.Width < 610 ? singleColumnHeight : wideHeight)
            : base.MeasureOverride(availableSize);

        private void OnViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
        {
            var viewport = e.EffectiveViewport;
            if (build is null || viewport.Height <= 0 || !double.IsFinite(viewport.Height)) return;
            double ahead = viewport.Height / 3;
            if (viewport.Bottom < -ahead || viewport.Top > Bounds.Height + ahead) return;

            EffectiveViewportChanged -= OnViewportChanged;
            Child = build();
            build = null;
        }
    }
}
