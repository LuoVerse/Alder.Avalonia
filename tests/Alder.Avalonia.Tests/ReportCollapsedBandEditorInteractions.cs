using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public class ReportCollapsedBandEditorInteractions
{
    [AvaloniaTheory]
    [InlineData(ReportBand.Header)]
    [InlineData(ReportBand.Footer)]
    public void CollapsedNodesKeepTheirGeometryButTheirContentCanBeEditedAndRestored(ReportBand band)
    {
        var header = band == ReportBand.Header;
        var node = new ReportElement(Guid.NewGuid(), ReportElementKind.Text, band, "Original", .14, header ? .1 : .85, .3, .08)
        { Value = "Original text", FontSize = 18 };
        var document = new AlderReportDocument { Elements = [node], BandEdges = header ? new(.18,.18,.8,.94) : new(.08,.3,.82,.82) };
        var editor = new AlderReportDesign { Document = document, EditorLanguage = "en-US" };
        var window = new AlderTestWindow { Content = editor, Width = 1440, Height = 960 };
        T Find<T>(string name) where T : Control => editor.GetVisualDescendants().OfType<T>().Single(c => AutomationProperties.GetName(c) == name);
        void Enter(AlderInput input, string value)
        {
            input.Text = value;
            input.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
        }
        try
        {
            window.Show(); Pump(window);
            var tree = editor.GetVisualDescendants().OfType<AlderTreeView>().Single();
            tree.SelectedItem = tree.GetVisualDescendants().OfType<AlderTreeViewItem>().Single(i => Equals(i.Tag, node.Id));
            foreach (var key in new[] { "Position X", "Position Y", "Width", "Height" })
            {
                var input = Find<AlderInput>(key);
                Assert.True(input.IsReadOnly);
                var committed = input.Text;
                Enter(input, "0");
                Assert.Equal(committed, input.Text);
            }
            Assert.False(Find<AlderButton>("Align").IsEnabled);
            Assert.True(Find<AlderButton>("Layer").IsEnabled);
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            canvas.Focus();
            foreach (var key in new[] { Key.Left, Key.Up, Key.Right, Key.Down })
                canvas.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key });
            Assert.Same(document, editor.Document);
            Assert.False(editor.IsModified);

            var name = Find<AlderInput>("Element name");
            Assert.False(name.IsReadOnly);
            Enter(name, "Retained");
            Find<AlderToggleButton>("Italic").IsChecked = true;
            var retained = node with { Name = "Retained", Italic = true };
            Assert.Equal(retained, Assert.Single(editor.Document.Elements));
            Assert.True(editor.Document.IsBandCollapsed(band));
            var restored = AlderReportDocument.FromJson(editor.Document.ToJson());
            Assert.Equal(retained, restored.Elements[0]);
            editor.Document = restored.WithEdge(header ? ReportBandEdge.HeaderBottom : ReportBandEdge.FooterTop,
                restored.EdgeMm(header ? ReportBandEdge.HeaderTop : ReportBandEdge.FooterBottom) + (header ? 20 : -20));
            Pump(window);
            Assert.False(editor.Document.IsBandCollapsed(band));
            tree.SelectedItem = tree.GetVisualDescendants().OfType<AlderTreeViewItem>().Single(i => Equals(i.Tag, node.Id));
            Assert.False(Find<AlderInput>("Height").IsReadOnly);
            Assert.True(Find<AlderButton>("Align").IsEnabled);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(ReportBand.Header, 0)]
    [InlineData(ReportBand.Footer, 0)]
    [InlineData(ReportBand.Header, .0002)]
    public void PaletteInsertsOnlyWhenTheDestinationCanContainAValidNode(ReportBand band, double bandHeight)
    {
        var header = band == ReportBand.Header;
        var document = new AlderReportDocument
        {
            BandEdges = header ? new(.18,.18+bandHeight,.8,.94) : new(.08,.3,.82-bandHeight,.82)
        };
        var editor = new AlderReportDesign { Document = document, EditorLanguage = "en-US" };
        var window = new AlderTestWindow { Content = editor, Width = 1440, Height = 960 };
        try
        {
            window.Show(); Pump(window);
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            var tree = editor.GetVisualDescendants().OfType<AlderTreeView>().Single();
            tree.SelectedItem = tree.GetVisualDescendants().OfType<AlderTreeViewItem>().Single(i => Equals(i.Tag, band));
            var tool = editor.GetVisualDescendants().OfType<AlderButton>().Single(b => AutomationProperties.GetName(b) == "Text");
            tool.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Same(document, editor.Document);
            Assert.False(editor.IsModified);

            // The part of the printable rectangle outside all three bands must not accept a drop.
            DragTo(header ? .05 : .96);
            Assert.Same(document, editor.Document);
            DragTo(.55);
            var inserted = Assert.Single(editor.Document.Elements);
            Assert.Equal(ReportBand.Body, inserted.Band);
            Assert.Equal(document.BandEdges, editor.Document.BandEdges);
            Assert.Equal(editor.Document.ToJson(), AlderReportDocument.FromJson(editor.Document.ToJson()).ToJson());

            void DragTo(double y)
            {
                var location = new ReportElement(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Body, "", .5, y, .001, .001);
                var from = tool.TranslatePoint(new Rect(tool.Bounds.Size).Center, window)!.Value;
                var to = canvas.TranslatePoint(canvas.OnScreen(location).Center, window)!.Value;
                window.MouseMove(from); window.MouseDown(from, MouseButton.Left);
                window.MouseMove(from + new Point(9,0), RawInputModifiers.LeftMouseButton);
                window.MouseMove(to, RawInputModifiers.LeftMouseButton); window.MouseUp(to, MouseButton.Left);
                Pump(window);
            }
        }
        finally { window.Close(); }
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
        Dispatcher.UIThread.RunJobs();
    }
}
