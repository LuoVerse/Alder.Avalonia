using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.Localization;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class WorkflowEditorViewModel : GalleryViewModel
{
    private static readonly IReadOnlyDictionary<string, string> CatalogIds = CreateCatalogIds();

    private static readonly FilePickerFileType WorkflowJson = new("JSON")
    {
        Patterns = ["*.json"], MimeTypes = ["application/json"], AppleUniformTypeIdentifiers = ["public.json"]
    };

    private GalleryMessage? status;

    [DynamicDependency(nameof(WorkflowEditorUser.UserId), typeof(WorkflowEditorUser))]
    [DynamicDependency(nameof(WorkflowEditorRole.RoleId), typeof(WorkflowEditorRole))]
    public WorkflowEditorViewModel()
    {
        Workflow = WorkflowExampleData.Create(Text, GetCatalogId);
        SaveCommand = ReactiveCommand.Create<AlderWorkflowDefinition>(Save);
        ExportCommand = ReactiveCommand.CreateFromTask<AlderWorkflowEditor>(ExportAsync);
    }

    public AlderWorkflowDefinition? Workflow { get => field; set => this.RaiseAndSetIfChanged(ref field, value); }
    public IReadOnlyList<WorkflowEditorUser> Users =>
        WorkflowExampleData.Users(Text).Select(item => new WorkflowEditorUser(GetCatalogId(item.Id), item.DisplayName)).ToArray();
    public IReadOnlyList<WorkflowEditorRole> Roles =>
        WorkflowExampleData.Roles(Text).Select(item => new WorkflowEditorRole(GetCatalogId(item.Id), item.DisplayName)).ToArray();
    public IReadOnlyList<WorkflowConditionOption> Conditions => WorkflowExampleData.Conditions(Text);
    public string Status => Display(status);
    public AlderWorkflowDefinition? SavedWorkflow { get; private set; }
    public string? SavedJson { get; private set; }
    public ICommand SaveCommand { get; }
    public ICommand ExportCommand { get; }

    private static string GetCatalogId(string exampleKey) => CatalogIds[exampleKey];

    private static IReadOnlyDictionary<string, string> CreateCatalogIds()
    {
        // Keep one set of mock IDs for the Gallery session, including when the example is reopened.
        var catalog = new Dictionary<string, string>(StringComparer.Ordinal);
        var usedIds = new HashSet<string>(StringComparer.Ordinal);
        var entries = WorkflowExampleData.Users(static key => key).Concat(WorkflowExampleData.Roles(static key => key));
        foreach (var entry in entries)
        {
            string id;
            do
            {
                var timestamp = DateTime.UtcNow;
                var suffix = Random.Shared.NextInt64(1_000_000_000_000);
                id = FormattableString.Invariant($"{timestamp:yyyyMMddHHmmssffffff}{suffix:D12}");
            } while (!usedIds.Add(id));
            catalog.Add(entry.Id, id);
        }
        return catalog;
    }

    private void Save(AlderWorkflowDefinition definition)
    {
        SavedWorkflow = definition;
        SavedJson = definition.ToJson();
        SetStatus(new("WorkflowEditorSaved", definition.Name));
    }

    private async Task ExportAsync(AlderWorkflowEditor editor)
    {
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

    private void SetStatus(GalleryMessage? message)
    {
        status = message;
        this.RaisePropertyChanged(nameof(Status));
    }
}

public sealed record WorkflowEditorUser(string UserId, string UserName);
public sealed record WorkflowEditorRole(string RoleId, string RoleName);
