using System.Windows.Input;

namespace AlderScenarioApp.ViewModels;

public sealed class RecordEditorViewModel : ViewModel
{
    private EditorRecord? selectedRecord;

    public RecordEditorViewModel()
    {
        SelectedRecord = Records[0];
        SaveCommand = new SampleCommand(() => SelectedRecord?.Save());
    }

    public IReadOnlyList<EditorRecord> Records { get; } =
    [
        new(1, "Release checklist", "Confirm the build, checks, and handoff."),
        new(2, "Keyboard review", "Verify focus and escape in the compact window."),
        new(3, "Support notes", "Record what users should try before reporting an issue.")
    ];

    public EditorRecord? SelectedRecord
    {
        get => selectedRecord;
        set
        {
            if (!Set(ref selectedRecord, value))
                return;

            Notify(nameof(HasSelection));
        }
    }

    public bool HasSelection => SelectedRecord is not null;
    public ICommand SaveCommand { get; }
}

public sealed class EditorRecord(int id, string title, string notes) : ViewModel
{
    private string savedTitle = title;
    private string draftTitle = title;
    private string draftNotes = notes;
    private bool hasSaved;

    public int Id { get; } = id;
    public string Title => savedTitle;
    public string SavedNotes { get; private set; } = notes;

    public string DraftTitle
    {
        get => draftTitle;
        set
        {
            if (Set(ref draftTitle, value ?? ""))
                HasSaved = false;
        }
    }

    public string DraftNotes
    {
        get => draftNotes;
        set
        {
            if (Set(ref draftNotes, value ?? ""))
                HasSaved = false;
        }
    }

    public bool HasSaved
    {
        get => hasSaved;
        private set => Set(ref hasSaved, value);
    }

    internal void Save()
    {
        if (string.IsNullOrWhiteSpace(DraftTitle))
            return;

        SavedNotes = DraftNotes;
        DraftTitle = DraftTitle.Trim();
        Set(ref savedTitle, DraftTitle, nameof(Title));
        HasSaved = true;
    }
}
