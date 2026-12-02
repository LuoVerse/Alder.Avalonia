using System.Collections.ObjectModel;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class CompactTabPage(string label, string detail, bool inventory = false, bool enabled = true) : GalleryViewModel
{
    public string Title => Text(label);
    public string Detail => Text(detail);
    public bool IsInventory { get; } = inventory;
    public bool IsEnabled { get; } = enabled;
}

public sealed class CompactTabsViewModel : GalleryViewModel
{
    public ObservableCollection<CompactTabPage> Pages { get; } = [];
    public CompactTabPage? Selected { get => field; set => this.RaiseAndSetIfChanged(ref field, value); }
    public ICommand Reorder { get; }
    public ICommand Close { get; }
    public ICommand Reset { get; }

    public CompactTabsViewModel()
    {
        Reorder = ReactiveCommand.Create<AlderTabReorderRequest>(r => Pages.Move(r.OldIndex, r.NewIndex));
        Close = ReactiveCommand.Create<CompactTabPage>(page =>
        {
            if (!page.IsInventory) return;
            int index = Pages.IndexOf(page);
            if (index < 0) return;
            bool selected = Selected == page;
            Pages.RemoveAt(index);
            if (selected)
                Selected = Pages.Skip(index).FirstOrDefault(p => p.IsEnabled) ?? Pages.Last(p => p.IsEnabled);
        });
        Reset = ReactiveCommand.Create(Restore);
        Restore();
    }

    private void Restore()
    {
        Pages.Clear();
        Pages.Add(new("CompactTabOverview", "CompactTabMaterial"));
        Pages.Add(new("CompactTabStock", "CompactTabMaterial", inventory: true));
        Pages.Add(new("CompactTabMovements", "CompactTabMovementsDetail"));
        Pages.Add(new("CompactTabDocuments", "CompactTabDocumentsDetail"));
        Pages.Add(new("CompactTabLog", "CompactTabLogDetail"));
        Pages.Add(new("CompactTabArchive", "CompactTabArchive", enabled: false));
        Selected = Pages[1];
    }
}
