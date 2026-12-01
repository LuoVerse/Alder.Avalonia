namespace AlderScenarioApp.ViewModels;

public sealed class EditableGridViewModel : ViewModel
{
    public IReadOnlyList<ReviewItem> Rows { get; } =
        [new("Draft release notes"), new("Review accessibility"), new("Verify installer")];
}

public sealed class ReviewItem(string title) : ViewModel
{
    private bool approved;
    public string Title { get; } = title;
    public bool Approved { get => approved; set => Set(ref approved, value); }
}
