using System.Globalization;
using System.Net.Mail;
using Alder.Avalonia.Gallery.Localization;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class InputGroupViewModel : GalleryViewModel
{
    public string? Website
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = "alder.example";

    public string? Email
    {
        get => field;
        set
        {
            if (field == value) return;
            this.RaiseAndSetIfChanged(ref field, value);
            this.RaisePropertyChanged(nameof(IsEmailInvalid));
        }
    } = "jane@";

    public string? Price
    {
        get => field;
        set
        {
            if (field == value) return;
            this.RaiseAndSetIfChanged(ref field, value);
            this.RaisePropertyChanged(nameof(IsPriceInvalid));
        }
    } = "0";

    public string? Feedback
    {
        get => field;
        set
        {
            if (field == value) return;
            this.RaiseAndSetIfChanged(ref field, value);
            this.RaisePropertyChanged(nameof(FeedbackCount));
            this.RaisePropertyChanged(nameof(IsFeedbackInvalid));
        }
    }

    public string FeedbackStatus => Display(FeedbackStatusMessage);

    private GalleryMessage FeedbackStatusMessage
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value, nameof(FeedbackStatus));
    } = "";

    public bool IsEmailInvalid => !MailAddress.TryCreate(Email, out var address) || address.Address != Email;
    public bool IsPriceInvalid => !decimal.TryParse(Price, NumberStyles.Number, DisplayCulture, out var price) || price <= 0;
    public bool IsFeedbackInvalid => Feedback?.Length > 500;
    public string FeedbackCount => $"{Feedback?.Length ?? 0}/500";

    public void SendFeedback()
    {
        if (string.IsNullOrWhiteSpace(Feedback) || IsFeedbackInvalid) return;
        Feedback = null;
        FeedbackStatusMessage = "FeedbackSubmitted";
    }
}
