using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class TreeViewExampleViewModel : GalleryViewModel
{
    public IReadOnlyList<TreeViewExampleNode> Nodes { get; } =
    [
        new("TreeViewProjects", new TreeViewExampleNode("TreeViewDesign", new TreeViewExampleNode("TreeViewResearch")),
            new TreeViewExampleNode("TreeViewEngineering")),
        new("TreeViewArchive", new TreeViewExampleNode("TreeView2025"))
    ];

    public Func<object, object> NodeKey { get; } = item => ((TreeViewExampleNode)item).Key;
    public Func<object, bool> HasChildren { get; } = item => ((TreeViewExampleNode)item).Children.Count > 0;
    public Func<object, CancellationToken, Task<IReadOnlyList<object>>> LoadChildren { get; } = async (item, token) =>
    {
        await Task.Delay(300, token);
        return ((TreeViewExampleNode)item).Children;
    };
    public IReadOnlyCollection<object>? CheckedKeys { get => field; set => this.RaiseAndSetIfChanged(ref field, value); }

    public TreeViewExampleNode? SelectedNode { get => field; set => this.RaiseAndSetIfChanged(ref field, value); }
}

public sealed class TreeViewExampleNode(string titleKey, params TreeViewExampleNode[] children) : GalleryViewModel
{
    public string Key => titleKey;
    public string Title => Text(titleKey);
    public IReadOnlyList<TreeViewExampleNode> Children { get; } = children;
}
