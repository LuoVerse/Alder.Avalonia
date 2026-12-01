# MVVM integration

**English** · [简体中文](mvvm-integration.zh-CN.md)

Alder uses standard Avalonia bindings and `ICommand`. Use the project's existing MVVM framework or implement `INotifyPropertyChanged` and `ICommand` directly. Declare the view's `x:DataType`, and give every item or content template its own type. Use compiled bindings for the actual view and set its runtime `DataContext` at the composition root or through a data template.

[Template data and page commands for tables, pickers, trees and maps](template-bindings.md)

## Decide who owns each state

| Owner | Examples and contract |
| --- | --- |
| ViewModel or application state | Routes, selected IDs, draft values, sort order, command eligibility, request state, errors, and settings. Expose appropriate types and raise property notifications. |
| Control and theme | Pointer and focus visuals, open or close animation, keyboard focus movement, and temporary text or drag state. Bind a public property when the host must observe or drive it. |
| View or UI service with an owner | Open dialogs and toasts, restore focus, or access platform services. Pass the result or request back to the ViewModel. Query or resolve the UI owner in the view layer. |

Use `TwoWay` for an editable field or selection the application saves. Use `OneWay` when the control displays derived state, such as `IsSubmitting` or an action bar shown for current selection. Set the mode in examples where ownership matters. For collection changes, use an observable collection or publish a replacement and raise `PropertyChanged`. Update UI-bound collections on the UI thread.

## Binding and command contracts

| Scenario | Bindings and types | Application behavior |
| --- | --- | --- |
| Text or fixed choice | `AlderTextField.Text` and `AlderSelect.SelectedItem` two-way. Use the selected item from `ItemsSource` and supply an item or selection template for object labels. | Save a stable choice key. Rebuild the options before restoring selection. |
| Numeric, date, or time input | Bind the component's `Value` two-way. Date and time pickers use `DateOnly?` and `TimeOnly?` respectively. Check each range or combined picker type in the resolved version. | Keep a real value and its units in the model. The view formats it for display. |
| Form submission | `AlderForm.SubmitCommand` consumes an `ICommand`, optionally with `SubmitCommandParameter`. Bind the button to the form's `Submit`. Bind `IsSubmitting` from the app. | The form validates and focuses the first invalid control. Use `INotifyDataErrorInfo` for domain validation. Keep the draft on failure and guard duplicate submissions. |
| Navigation or resizable panes | Bind `AlderSidebar.SelectedItem` to the route object. Bind `AlderResizablePanel.Size` as `GridLength?` and `IsCollapsed` as `bool` for persisted splits. | Persist route keys or panel size with its unit. Use a separate preference for a desktop rail and transient compact overlay state. |
| Sort, selection, and bulk actions | Bind `AlderTable.RowKeySelector` as `Func<object, object>`. Bind `SelectedKeys` as `IReadOnlyCollection<object>?` two-way and use `AlderTableSort?` for the sort descriptor. Bind `AlderActionBar.IsOpen` one-way from selection when that is its source. | Keep the original key types across reloads. Define whether filtered-out keys stay selected. Use `DismissCommand` to clear selection and recheck current eligibility before running bulk commands. |
| Drag to reorder | `AlderDataGrid.ReorderCommand` receives `DataGridReorderRequest`. `AlderKanban.ReorderCommand` receives `KanbanMoveRequest`. | Resolve source, target, and destination from current state, apply the move to the data, and persist the resulting order. |
| Uploads | `AlderDropZone.FilesChangedCommand` receives `DropZoneFilesChangedEventArgs`. Retry and removal commands receive `AlderDropZoneFile`. | Queue valid candidates, control progress and cancellation in the application, and avoid replaying uploads on restoration. |
| Conversation and approval | Bind `AlderPromptInput.Text` two-way. Drive `IsSubmitting`, `IsRunning`, `SendCommand`, and `StopCommand` from the actual request. Use `AlderApprovalCard.CommandParameter` for the request ID. | Approval sets `Decision` before invoking its command. Validate the pending request from application state and record one decision per request ID. |

[Shell and settings bindings](../../samples/Alder.Avalonia.Scenarios/README.md) · [Data binding examples](data-controls.md) · [Command and overlay examples](navigation-and-actions.md) · [Chat and streaming](chat-and-markdown.md)

## Show a selected record with a typed template

Let the page ViewModel supply a notifying `Details` property of type `WorkItem?` and a derived `HasDetails`. In a page body, use `AlderContentControl` to hold both the bound content and the template. Give the template its own `x:DataType`. The `Content` binding reads the page ViewModel, and bindings inside the template read the selected row.

~~~xml
<alder:AlderContentControl Content="{CompiledBinding Details}"
                           IsVisible="{CompiledBinding HasDetails}">
  <alder:AlderContentControl.ContentTemplate>
    <DataTemplate x:DataType="local:WorkItem">
      <StackPanel Spacing="4">
        <alder:AlderTextBlock Text="{CompiledBinding Title}" FontWeight="SemiBold"
                              TextWrapping="Wrap" />
        <alder:AlderTextBlock Text="{CompiledBinding Description}" TextWrapping="Wrap" />
      </StackPanel>
    </DataTemplate>
  </alder:AlderContentControl.ContentTemplate>
</alder:AlderContentControl>
~~~

Use the project's own row type in the `local` namespace. When reviewing a scrollable detail pane, confirm that the title and description actually render after selection and after switching layout. A bare `ContentPresenter` placed directly in a scroll viewer can leave the detail body empty even when the ViewModel has a selected record. [Keyboard and compact layout](data-controls.md#keyboard-access-and-compact-details)

## Copy a validated save form

Use these three blocks as `ProfileView.axaml`, `ProfileView.axaml.cs`, and `ProfileViewModel.cs`. Adapt the `Example` namespace and load `AlderTheme` in the application. The host supplies the model, for example `new ProfileView { DataContext = new ProfileViewModel(SaveProfileAsync) }`.

~~~xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:alder="using:Alder.Avalonia.Controls"
             xmlns:vm="using:Example"
             x:Class="Example.ProfileView" x:DataType="vm:ProfileViewModel">
  <alder:AlderForm x:Name="ProfileForm" SubmitCommand="{CompiledBinding SaveCommand}"
                   IsSubmitting="{CompiledBinding IsSubmitting}" AutomationProperties.Name="Profile">
    <StackPanel Spacing="12">
      <alder:AlderTextField Label="Display name" IsRequired="True"
                           IsReadOnly="{CompiledBinding IsSubmitting}"
                           Text="{CompiledBinding DisplayName, Mode=TwoWay}" />
      <alder:AlderAlert Title="Could not save" Description="Your draft is ready to retry."
                        Color="Danger" IsVisible="{CompiledBinding HasError}" />
      <alder:AlderTextBlock Text="Profile saved" IsVisible="{CompiledBinding HasSaved}" />
      <alder:AlderButton Content="Save" Command="{CompiledBinding #ProfileForm.Submit}"
                         IsPending="{CompiledBinding IsSubmitting}" HorizontalAlignment="Left" />
    </StackPanel>
  </alder:AlderForm>
</UserControl>
~~~

~~~csharp
using Avalonia.Controls;

namespace Example;

public sealed partial class ProfileView : UserControl
{
    public ProfileView() => InitializeComponent();
}
~~~

The save callback returns `true` only after persistence succeeds and returns `false` for expected business or service failures. Supply a callback that maps infrastructure failures to the application's error policy. This model handles `IOException` as a retryable failure. It starts on the UI thread and publishes its state there. Keep the application's existing async command implementation if it already handles cancellation and error reporting.

~~~csharp
using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Example;

public sealed class ProfileViewModel : INotifyPropertyChanged
{
    private enum SaveState { Idle, Saving, Saved, Failed }

    private readonly Func<string, Task<bool>> saveProfile;
    private readonly SubmitCommand submit;
    private SaveState state;
    private string displayName = "";

    public ProfileViewModel(Func<string, Task<bool>> saveProfile)
    {
        this.saveProfile = saveProfile;
        submit = new SubmitCommand(this);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string DisplayName
    {
        get => displayName;
        set
        {
            if (displayName == value)
                return;

            displayName = value;
            Notify(nameof(DisplayName));
            if (!IsSubmitting)
                SetState(SaveState.Idle);
        }
    }

    public ICommand SaveCommand => submit;
    public bool IsSubmitting => state == SaveState.Saving;
    public bool HasError => state == SaveState.Failed;
    public bool HasSaved => state == SaveState.Saved;

    private async Task SaveAsync()
    {
        if (IsSubmitting || string.IsNullOrWhiteSpace(DisplayName))
            return;

        var name = DisplayName.Trim();
        var outcome = SaveState.Idle;
        SetState(SaveState.Saving);
        try
        {
            outcome = await saveProfile(name) ? SaveState.Saved : SaveState.Failed;
        }
        catch (IOException)
        {
            outcome = SaveState.Failed;
        }
        finally
        {
            SetState(outcome);
        }
    }

    private void SetState(SaveState next)
    {
        if (state == next)
            return;

        state = next;
        Notify(nameof(IsSubmitting));
        Notify(nameof(HasError));
        Notify(nameof(HasSaved));
        submit.Refresh();
    }

    private void Notify(string property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));

    private sealed class SubmitCommand(ProfileViewModel owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => !owner.IsSubmitting;
        public async void Execute(object? parameter) => await owner.SaveAsync();
        public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
~~~

The command stays available for an empty field so the form can show the required error on submit. A separate guard protects the save operation. The button invokes the form's command, which handles validation and then calls the ViewModel. Try an empty value, an in-flight save, a failed save followed by retry, and a successful change. [Gallery form example](../../samples/Alder.Avalonia.Gallery/Views/FormExample.axaml) · [Feedback patterns](feedback.md)
