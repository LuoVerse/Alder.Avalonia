using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.Localization;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class WorkflowEditorViewModel : GalleryViewModel
{
    private static readonly WorkflowExampleKind[] Examples = Enum.GetValues<WorkflowExampleKind>();
    private static readonly FilePickerFileType WorkflowJson = new("JSON")
    {
        Patterns = ["*.json"], MimeTypes = ["application/json"], AppleUniformTypeIdentifiers = ["public.json"]
    };

    private readonly Dictionary<WorkflowExampleKind, AlderWorkflowDefinition?> drafts = [];
    private readonly Dictionary<WorkflowExampleKind, (AlderWorkflowDefinition Snapshot, string Json)> savedDrafts = [];
    private WorkflowExampleKind example;
    private GalleryMessage? status;

    [DynamicDependency(nameof(WorkflowEditorUser.UserId), typeof(WorkflowEditorUser))]
    [DynamicDependency(nameof(WorkflowEditorRole.RoleId), typeof(WorkflowEditorRole))]
    public WorkflowEditorViewModel()
    {
        Workflow = WorkflowExampleData.CreateLeaveTemplate(Text);
        SaveCommand = ReactiveCommand.Create<AlderWorkflowDefinition>(Save);
        ReopenCommand = ReactiveCommand.Create(Reopen);
        ExportCommand = ReactiveCommand.CreateFromTask<AlderWorkflowEditor>(ExportAsync);
        ImportCommand = ReactiveCommand.CreateFromTask<AlderWorkflowEditor>(ImportAsync);
    }

    public IReadOnlyList<WorkflowExampleKind> ExampleKinds => Examples;
    public Func<object?, string?> ExampleCaption
    {
        get
        {
            var captions = Examples.ToDictionary(kind => kind, kind => Text(WorkflowExampleData.ExampleLabelKey(kind)));
            return item => item is WorkflowExampleKind kind ? captions.GetValueOrDefault(kind) : null;
        }
    }
    public WorkflowExampleKind Example { get => example; set => OpenExample(value); }
    public AlderWorkflowDefinition? Workflow { get => field; set => this.RaiseAndSetIfChanged(ref field, value); }
    public IReadOnlyList<WorkflowEditorUser> Users =>
        WorkflowExampleData.Users(Text).Select(item => new WorkflowEditorUser(item.Id, item.DisplayName)).ToArray();
    public IReadOnlyList<WorkflowEditorRole> Roles =>
        WorkflowExampleData.Roles(Text).Select(item => new WorkflowEditorRole(item.Id, item.DisplayName)).ToArray();
    public IReadOnlyList<WorkflowConditionOption> Conditions => Example == WorkflowExampleKind.Leave
        ? WorkflowExampleData.LeaveFields(Text) : WorkflowExampleData.ExpenseFields(Text);
    public IReadOnlyList<WorkflowTimeoutAction> TimeoutActions { get; } =
        [WorkflowTimeoutAction.AutoApprove, WorkflowTimeoutAction.Wait, WorkflowTimeoutAction.RouteToNode];
    public string Status => Display(status);
    public AlderWorkflowDefinition? SavedWorkflow => savedDrafts.TryGetValue(Example, out var draft) ? draft.Snapshot : null;
    public string? SavedJson => savedDrafts.GetValueOrDefault(Example).Json;
    public bool HasSavedDraft => SavedJson is not null;
    public ICommand SaveCommand { get; }
    public ICommand ReopenCommand { get; }
    public ICommand ExportCommand { get; }
    public ICommand ImportCommand { get; }

    private void OpenExample(WorkflowExampleKind kind, AlderWorkflowDefinition? imported = null)
    {
        if (!Examples.Contains(kind) || kind == Example && imported is null) return;
        if (kind != Example)
        {
            drafts[Example] = Workflow;
            this.RaiseAndSetIfChanged(ref example, kind, nameof(Example));
            this.RaisePropertyChanged(nameof(Conditions));
            NotifySavedDraftChanged();
        }

        Workflow = imported ?? drafts.GetValueOrDefault(kind) ?? (kind == WorkflowExampleKind.Leave
            ? WorkflowExampleData.CreateLeaveTemplate(Text) : WorkflowExampleData.CreateExpenseTemplate(kind, Text));
        SetStatus(null);
    }

    private void Save(AlderWorkflowDefinition definition)
    {
        savedDrafts[Example] = (definition, definition.ToJson());
        NotifySavedDraftChanged();
        SetStatus(new("WorkflowEditorSaved", definition.Name));
    }

    private void NotifySavedDraftChanged()
    {
        this.RaisePropertyChanged(nameof(SavedWorkflow));
        this.RaisePropertyChanged(nameof(SavedJson));
        this.RaisePropertyChanged(nameof(HasSavedDraft));
    }

    private void Reopen()
    {
        if (SavedJson is not { } json) return;
        var definition = AlderWorkflowDefinition.FromJson(json);
        Workflow = definition;
        SetStatus(new("WorkflowEditorReopened", definition.Name));
    }

    private async Task ExportAsync(AlderWorkflowEditor editor)
    {
        if (editor.ValidateWorkflow().FirstOrDefault() is { } issue)
        {
            SetStatus(new("WorkflowEditorExportBlocked", issue));
            return;
        }
        if (TopLevel.GetTopLevel(editor)?.StorageProvider is not { CanSave: true } storage)
        {
            SetStatus("WorkflowEditorStorageUnavailable");
            return;
        }
        try
        {
            string json = editor.GetWorkflow().ToJson();
            using var file = await storage.SaveFilePickerAsync(new()
            {
                Title = Text("WorkflowEditorExport"), SuggestedFileName = "workflow.json", DefaultExtension = "json",
                FileTypeChoices = [WorkflowJson], ShowOverwritePrompt = true
            });
            if (file is null) return;
            await using (var stream = await file.OpenWriteAsync())
            {
                if (stream.CanSeek) stream.SetLength(0);
                await using var writer = new StreamWriter(stream);
                await writer.WriteAsync(json);
            }
            SetStatus(new("WorkflowEditorExported", file.Name));
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            SetStatus(new("WorkflowEditorFileError", error.Message));
        }
    }

    private async Task ImportAsync(AlderWorkflowEditor editor)
    {
        if (TopLevel.GetTopLevel(editor)?.StorageProvider is not { CanOpen: true } storage)
        {
            SetStatus("WorkflowEditorStorageUnavailable");
            return;
        }
        try
        {
            var files = await storage.OpenFilePickerAsync(new()
            {
                Title = Text("WorkflowEditorImport"), FileTypeFilter = [WorkflowJson]
            });
            using var file = files.FirstOrDefault();
            if (file is null) return;
            using var reader = new StreamReader(await file.OpenReadAsync());
            var definition = AlderWorkflowDefinition.FromJson(await reader.ReadToEndAsync());
            OpenExample(WorkflowExampleData.IdentifyExample(definition) ?? Example, definition);
            SetStatus(new("WorkflowEditorImported", file.Name));
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or JsonException)
        {
            SetStatus(new("WorkflowEditorFileError", error.Message));
        }
    }

    private void SetStatus(GalleryMessage? message)
    {
        status = message;
        this.RaisePropertyChanged(nameof(Status));
    }
}

public sealed record WorkflowEditorUser(string UserId, string UserName);
public sealed record WorkflowEditorRole(string RoleId, string RoleName);
