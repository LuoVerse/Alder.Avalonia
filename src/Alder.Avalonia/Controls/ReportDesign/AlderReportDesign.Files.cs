using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderReportDesign
{
    private bool fileBusy;
    private static readonly FilePickerFileType TemplateFile = new("Report JSON") { Patterns = ["*.json"], MimeTypes = ["application/json"] };
    private Task<DialogResult> ConfirmReplace() => Document == saved ? Task.FromResult(DialogResult.OK) :
        dialogs.Show(T("DiscardChanges"), new MessageBoxOptions
        {
            Title = T("Unsaved"),
            Buttons = DialogButtons.OKCancel,
            PrimaryText = T("Continue"),
            CancelText = T("Cancel")
        }, this);

    private async Task NewAsync()
    {
        if (fileBusy) return;
        fileBusy = true;
        try
        {
            if (await ConfirmReplace() != DialogResult.OK) return;
            SetCurrentValue(DocumentProperty, new AlderReportDocument { Name = T("Untitled") });
            saved = null;
            feedback = ""; canvas.Preview = false; Refresh();
        }
        finally { fileBusy = false; }
    }

    private async Task OpenAsync()
    {
        if (fileBusy) return;
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanOpen: true } storage)
        {
            feedback = T("StorageUnavailable"); UpdateStatus(); return;
        }
        fileBusy = true;
        try
        {
            var files = await storage.OpenFilePickerAsync(new() { Title = T("Open"), FileTypeFilter = [TemplateFile] });
            if (files.Count == 0) return;
            using var chosen = files[0];
            var document = await ReadTemplateAsync(chosen);
            if (await ConfirmReplace() != DialogResult.OK) return;
            SetCurrentValue(DocumentProperty, document);
            filename = chosen.Name; canvas.Preview = false; Refresh();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
        { feedback = T("OpenError"); UpdateStatus(); }
        finally { fileBusy = false; }
    }

    private async Task SaveAsync()
    {
        if (fileBusy) return;
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanSave: true } storage)
        {
            feedback = T("StorageUnavailable"); UpdateStatus(); return;
        }
        fileBusy = true;
        try
        {
            var snapshot = Document;
            using var target = await storage.SaveFilePickerAsync(new()
            {
                Title = T("Save"),
                SuggestedFileName = filename.Length > 0 ? filename : string.Concat(Document.Name.Split(Path.GetInvalidFileNameChars())) + ".report.json",
                DefaultExtension = "json",
                FileTypeChoices = [TemplateFile]
            });
            if (target is null) return;
            await WriteTemplateAsync(target, snapshot);
            saved = snapshot; filename = target.Name; feedback = ""; UpdateStatus();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        { feedback = T("SaveError"); UpdateStatus(); }
        finally { fileBusy = false; }
    }

    internal static async Task<AlderReportDocument> ReadTemplateAsync(IStorageFile source)
    {
        await using var stream = await source.OpenReadAsync();
        using var reader = new StreamReader(stream);
        return AlderReportDocument.FromJson(await reader.ReadToEndAsync());
    }

    internal static async Task WriteTemplateAsync(IStorageFile target, AlderReportDocument snapshot)
    {
        string json = snapshot.ToJson();
        if (target.TryGetLocalPath() is { } path)
        {
            var temp = Path.Combine(Path.GetDirectoryName(path)!, Path.GetRandomFileName());
            try { await File.WriteAllTextAsync(temp, json); File.Move(temp, path, true); }
            finally { File.Delete(temp); }
        }
        else
        {
            await using var stream = await target.OpenWriteAsync();
            if (stream.CanSeek) stream.SetLength(0);
            await stream.WriteAsync(Encoding.UTF8.GetBytes(json));
        }
    }

    private async Task DataAsync()
    {
        var input = new AlderInput
        {
            AcceptsReturn = true,
            FullWidth = true,
            Height = 300,
            Text = SampleData?.ToJsonString() ?? "{}"
        };
        AutomationProperties.SetName(input, T("Data"));
        var error = Text("", 13, muted: true);
        var apply = Button("Apply", "check", variant: ButtonVariant.Primary);
        var cancel = Button("Cancel", "close");
        var panel = new StackPanel { Spacing = 8, Children = { input, error, Row(8, cancel, apply) } };
        cancel.Click += (_, _) => Dialog.Close(cancel);
        apply.Click += (_, _) =>
        {
            try
            {
                if (JsonNode.Parse(input.Text ?? "") is not JsonObject data) throw new JsonException();
                canvas.Page = 0;
                SetCurrentValue(SampleDataProperty, data);
                Dialog.Close(apply, DialogResult.OK);
            }
            catch (JsonException) { error.Text = T("InvalidData"); }
        };
        await dialogs.Show(panel, new DialogOptions { Title = T("Data"), MaxWidth = 600 }, this);
    }

    private async Task ChooseImageAsync(Guid id)
    {
        if (fileBusy) return;
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanOpen: true } storage)
        {
            feedback = T("StorageUnavailable"); UpdateStatus(); return;
        }
        fileBusy = true;
        try
        {
            var files = await storage.OpenFilePickerAsync(new() { Title = T("ChooseImage"), FileTypeFilter = [new("Image") { Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp"] }] });
            if (files.Count == 0) return;
            using var chosen = files[0];
            await using var source = await chosen.OpenReadAsync();
            using var buffer = new MemoryStream(); await source.CopyToAsync(buffer); buffer.Position = 0;
            using var bitmap = global::Avalonia.Media.Imaging.Bitmap.DecodeToWidth(buffer, 1024);
            using var png = new MemoryStream(); bitmap.Save(png, global::Avalonia.Media.Imaging.PngBitmapEncoderOptions.Default);
            if (Document.Elements.FirstOrDefault(n => n.Id == id) is { } node) EditNode(node with { ImageData = Convert.ToBase64String(png.ToArray()) });
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        { feedback = T("ImageError"); UpdateStatus(); }
        finally { fileBusy = false; }
    }
}
