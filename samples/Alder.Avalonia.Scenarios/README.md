# Alder.Avalonia scenario examples

**English** · [简体中文场景指南](../../docs/SCENARIOS.zh-CN.md)

This standalone desktop project uses `AlderTheme` with compiled bindings. It needs the .NET 11 SDK.

| Scenario | AXAML | ViewModel |
| --- | --- | --- |
| Application shell with an icon rail and compact drawer | [WorkspaceWindow](Views/WorkspaceWindow.axaml) | [WorkspaceViewModel](ViewModels/WorkspaceViewModel.cs) |
| Filtered table with inline details and bulk actions | [WorkItemsView](Views/WorkItemsView.axaml) | [WorkItemsViewModel](ViewModels/WorkItemsViewModel.cs) |
| Preferences with a live theme selector and a switch | [SettingsView](Views/SettingsView.axaml) | [SettingsViewModel](ViewModels/SettingsViewModel.cs) |
| Master–detail editing with drafts retained by record | [RecordEditorView](Views/RecordEditorView.axaml) | [RecordEditorViewModel](ViewModels/RecordEditorViewModel.cs) |
| Validated setup wizard with back navigation | [ProjectSetupView](Views/ProjectSetupView.axaml) | [ProjectSetupViewModel](ViewModels/ProjectSetupViewModel.cs) |
| Dashboard with period selection, KPIs and responsive charts | [DashboardView](Views/DashboardView.axaml) | [DashboardViewModel](ViewModels/DashboardViewModel.cs) |
| Approval workflow | [ApprovalFlowView](Views/ApprovalFlowView.axaml) | [ApprovalFlowViewModel](ViewModels/ApprovalFlowViewModel.cs) |
| Streaming chat | [StreamingChatView](Views/StreamingChatView.axaml) | [StreamingChatViewModel](ViewModels/StreamingChatViewModel.cs) |
| Review checklist | [EditableGridView](Views/EditableGridView.axaml) | [EditableGridViewModel](ViewModels/EditableGridViewModel.cs) |
| Device table, picker and marker popup command | [DeviceMapView](Views/DeviceMapView.axaml) | [DeviceMapViewModel](ViewModels/DeviceMapViewModel.cs) |

Run from the repository root using the library checkout.

~~~sh
dotnet run --project samples/Alder.Avalonia.Scenarios
~~~

To try the same sample in another workspace, copy this project folder and set `AlderPackageVersion` to use the 2.0.1 NuGet package.

~~~sh
dotnet run --project Alder.Avalonia.Scenarios -p:AlderPackageVersion=2.0.1
~~~

If the version is unavailable in the configured feeds, add a feed that contains the release package or use the matching source checkout. For a local source reference, set `AlderProject` to the full path of its `Alder.Avalonia.csproj`.

- Resize below 768 DIP and use the navigation toggle to switch pages. Selecting a different route closes the drawer.
- Select one work item to see its details and select several to use the bulk action. Filter by Open and complete the selected records to see them leave the filtered view. Clear the filters to see them with the new status.
- Open Settings and change the theme. Return to Work items and check that the current filter remains. The sample keeps its data and preferences in memory.
- In Record editor, change a title, select another record, and return before saving. Resize to move the inspector below the list.
- In Project setup, try continuing with an empty name, go back after providing the owner, then finish. The draft stays in the ViewModel.
- In Dashboard, change the period and confirm both charts and totals use it. At narrow widths, chart widgets stack.

[Scenario selection guide](../../docs/SCENARIOS.md) · [Setting up another workspace](../../docs/AI-USAGE.md)

Install this folder as a project template with `dotnet new install ./samples/Alder.Avalonia.Scenarios` from the checkout or offline archive root. Run `dotnet new alder-workspace -n MyWorkspace` to create a project with consumer AGENTS.md instructions and the sample pages.
