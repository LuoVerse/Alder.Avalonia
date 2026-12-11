using System.Windows.Input;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class MaskedTextBoxViewModel : GalleryViewModel
{
    private string? phone;
    private string? submittedPhone;

    public string? Phone
    {
        get => phone;
        set => this.RaiseAndSetIfChanged(ref phone, value);
    }

    public string? SubmittedPhone
    {
        get => submittedPhone;
        private set => this.RaiseAndSetIfChanged(ref submittedPhone, value);
    }

    public ICommand SavePhone { get; }

    public MaskedTextBoxViewModel() => SavePhone = ReactiveCommand.Create<string>(value => { SubmittedPhone = value; });
}
