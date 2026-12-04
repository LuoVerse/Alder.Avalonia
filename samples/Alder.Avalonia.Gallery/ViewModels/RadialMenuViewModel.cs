using System.Windows.Input;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class RadialMenuViewModel : GalleryViewModel
{
    private double openMilliseconds = 600;
    private string? lastAction;

    public RadialMenuViewModel() => Invoke = ReactiveCommand.Create<string>(key =>
    {
        lastAction = key;
        this.RaisePropertyChanged(nameof(Feedback));
    });

    public ICommand Invoke { get; }
    public TimeSpan OpenDuration => TimeSpan.FromMilliseconds(OpenMilliseconds);
    public string DurationText => Format("RadialMenuDuration", (int)OpenMilliseconds);
    public string? Feedback => lastAction is null ? null : Format("SelectedAction", Text(lastAction));

    public double OpenMilliseconds
    {
        get => openMilliseconds;
        set
        {
            this.RaiseAndSetIfChanged(ref openMilliseconds, value);
            this.RaisePropertyChanged(nameof(OpenDuration));
            this.RaisePropertyChanged(nameof(DurationText));
        }
    }
}
