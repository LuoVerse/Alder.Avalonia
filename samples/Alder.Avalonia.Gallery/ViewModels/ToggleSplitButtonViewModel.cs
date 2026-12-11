using System.Windows.Input;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class ToggleSplitButtonViewModel : GalleryViewModel
{
    private bool bulletsEnabled;
    private string bulletStyle = "solid";

    public bool BulletsEnabled
    {
        get => bulletsEnabled;
        set => this.RaiseAndSetIfChanged(ref bulletsEnabled, value);
    }

    public bool IsSolid => bulletStyle == "solid";
    public bool IsHollow => bulletStyle == "hollow";
    public bool IsSquare => bulletStyle == "square";
    public string BulletGlyph => bulletStyle switch { "hollow" => "◦", "square" => "▪", _ => "•" };

    public ICommand ChooseBulletStyle { get; }

    public ToggleSplitButtonViewModel() => ChooseBulletStyle = ReactiveCommand.Create<string>(style =>
    {
        bulletStyle = style;
        BulletsEnabled = true;
        this.RaisePropertyChanged(nameof(IsSolid));
        this.RaisePropertyChanged(nameof(IsHollow));
        this.RaisePropertyChanged(nameof(IsSquare));
        this.RaisePropertyChanged(nameof(BulletGlyph));
    });
}
