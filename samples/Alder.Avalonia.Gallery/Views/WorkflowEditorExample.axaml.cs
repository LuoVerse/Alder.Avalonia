using Alder.Avalonia.Gallery.Controls;
using Alder.Avalonia.Gallery.ViewModels;
using Avalonia.Controls;

namespace Alder.Avalonia.Gallery.Views;

public partial class WorkflowEditorExample : UserControl
{
    public WorkflowEditorExample()
    {
        InitializeComponent();
        DataContext = new WorkflowEditorViewModel();
        SampleUsage.DeferSources(() => SampleUsage.SetSourceFiles(
            [Source(nameof(WorkflowEditorExample) + ".axaml")],
            [Source(nameof(WorkflowEditorViewModel) + ".cs"), Source(nameof(WorkflowExampleData) + ".cs"),
                Source(nameof(WorkflowEditorExample) + ".axaml.cs")]));
    }

    private static (string Name, string Text) Source(string name) => (name, GalleryExampleSources.FullFile(name));
}
