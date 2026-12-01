using System.Windows.Input;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class DateTimePickerViewModel : GalleryViewModel
{
    private static readonly DateTime SampleValue = new(2026, 11, 28, 9, 30, 0);

    public DateTimePickerViewModel()
    {
        Reset = ReactiveCommand.Create(() => { Value = SampleValue; });
    }

    public DateTime? Value { get => field; set => this.RaiseAndSetIfChanged(ref field, value); } = SampleValue;
    public ICommand Reset { get; }
}
