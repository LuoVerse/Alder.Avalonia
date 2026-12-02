using System.Text.Json.Nodes;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Samples;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class ReportDesignViewModel : GalleryViewModel
{
    public AlderReportDocument Template { get => field; set => this.RaiseAndSetIfChanged(ref field, value); } = DispatchSample.CreateDocument();
    public JsonObject SampleData { get; } = DispatchSample.CreateData();
    public string EditorLanguage => DisplayCulture.Name;
}
