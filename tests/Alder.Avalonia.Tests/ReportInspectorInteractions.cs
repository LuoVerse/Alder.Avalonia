using System.Text.Json;
using System.Text.Json.Nodes;
using Alder.Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public class ReportInspectorInteractions
{
    [AvaloniaFact]
    public void NativePropertiesEditAFieldInPointsAndMillimetresAndRoundTripItsStyle()
    {
        var field = new ReportElement(Guid.NewGuid(), ReportElementKind.Field, ReportBand.Header, "Customer", 0, .1, .4, .1)
        { FontSize = 22, Value = "Header.Name", AlignRight = true };
        var editor = new AlderReportDesign
        {
            EditorLanguage = "en-US",
            SampleData = new JsonObject { ["Header"] = new JsonObject { ["Name"] = "One", ["Reference"] = "Two" } },
            Document = new() { Elements = [field], Margins = new(28, 10, 4, 20) }
        };
        var window = new AlderTestWindow { Width = 1440, Height = 960, Content = editor };
        T Named<T>(string caption) where T : Control =>
            Assert.Single(editor.GetVisualDescendants().OfType<T>(), control => AutomationProperties.GetName(control) == caption);
        void Pump() { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(1); }
        try
        {
            window.Show(); Pump();
            var font = Named<AlderSelect>("Font");
            Assert.Equal(12, font.FontSize);
            var selectedLabel = Assert.IsType<AlderTextBlock>(font.SelectionTemplate!.Build("PuHuiTi"));
            var optionLabel = Assert.IsType<AlderTextBlock>(font.ItemTemplate!.Build("PuHuiTi"));
            Assert.All(new[] { selectedLabel, optionLabel }, label =>
            {
                Assert.Equal(1, label.MaxLines);
                Assert.Equal(TextWrapping.NoWrap, label.TextWrapping);
                Assert.Equal(TextTrimming.CharacterEllipsis, label.TextTrimming);
                Assert.Equal(12, label.FontSize);
                Assert.Equal("Alibaba PuHuiTi", AlderToolTip.GetTip(label));
            });
            var pointSize = Named<AlderNumberField>("Font size (pt)");
            Assert.Equal(16.5m, pointSize.Value);
            Assert.Equal((3m,108m,.5m), (pointSize.Minimum,pointSize.Maximum,pointSize.Increment));
            var steppers = pointSize.GetVisualDescendants().OfType<RepeatButton>().ToArray();
            Assert.Equal(2, steppers.Length);
            Assert.All(steppers, button =>
            {
                Assert.Equal(24, button.Bounds.Width);
                Assert.Equal(36, button.Bounds.Height);
                Assert.Equal(12, Assert.IsType<AlderPathIcon>(button.Content).Width);
            });
            Named<AlderSelect>("Field path").SelectedItem = "Header.Reference";
            font.SelectedItem = nameof(ReportFontFamily.Serif);
            pointSize.Value = 18.4m;
            Assert.Equal(18.5m, pointSize.Value);
            Named<AlderToggleButton>("Bold").IsChecked = true;
            Named<AlderToggleButton>("Italic").IsChecked = true;
            Named<AlderToggleButton>("Underline").IsChecked = true;
            Named<AlderSegment>("Alignment").SelectedKey = "AlignCenter";
            Named<AlderCellColorPicker>("Text color").Value = AlderColorValue.Parse("#A2081F");
            var x = Named<AlderInput>("Position X");
            x.Text = "12";
            x.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            var width = Named<AlderInput>("Width");
            width.Text = "80";
            width.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            var stored = Assert.Single(AlderReportDocument.FromJson(editor.Document.ToJson()).Elements);
            Assert.Equal("Header.Reference", stored.Value);
            Assert.Equal(ReportFontFamily.Serif, stored.FontFamily);
            Assert.Equal(18.5, stored.FontSize * .75, 8);
            Assert.True(stored.Bold && stored.Italic && stored.Underline && stored.AlignCenter);
            Assert.False(stored.AlignRight);
            Assert.Equal("#A2081F", stored.TextColor);
            Assert.Equal(12, stored.X * 265, 8);
            Assert.Equal(80, stored.Width * 265, 8);

            var bind = Named<AlderSelect>("Field path");
            bind.SelectedItem = "Enter custom path…";
            var custom = Named<AlderInput>("Enter custom path…");
            custom.Text = "Unlisted.Value";
            custom.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            Assert.Equal("Unlisted.Value", editor.Document.Elements[0].Value);
            Assert.Equal("Unlisted.Value", bind.SelectedItem);

            var tree = Assert.Single(editor.GetVisualDescendants().OfType<AlderTreeView>());
            tree.SelectedItem = tree.GetVisualDescendants().OfType<AlderTreeViewItem>().Single(i => Equals(i.Tag, ReportBand.Header));
            Pump();
            Assert.DoesNotContain(editor.GetVisualDescendants(), c => c is AlderCellColorPicker);
            Assert.Contains(editor.GetVisualDescendants().OfType<AlderTextBlock>(), t => t.Text == "Select an element to edit its properties");
        }
        finally { window.Close(); }
    }

    [Fact]
    public void UnstyledTemplatesRetainTheirInheritedTypefaceLegacyAlignmentAndDipUnits()
    {
        var original = new ReportElement(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Header, "Title", 0, 0, .4, .2)
        { Value = "Hello", FontSize = 32, AlignRight = true };
        var doc = new AlderReportDocument { Elements = [original] };
        var json = doc.ToJson();
        Assert.DoesNotContain("\"fontFamily\"", json);
        Assert.Equal(original, Assert.Single(AlderReportDocument.FromJson(json).Elements));
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson((doc with { Elements = [original with { TextColor = "invalid-ink" }] }).ToJson()));
    }
}
