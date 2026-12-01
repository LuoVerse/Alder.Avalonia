# Alder.Avalonia scenario examples

**English** · [简体中文场景指南](../../docs/SCENARIOS.zh-CN.md)

This standalone desktop project uses `AlderTheme` with compiled bindings. It needs the .NET 11 SDK.

| Scenario | AXAML | ViewModel |
| --- | --- | --- |
| Application shell with an icon rail and compact drawer | [WorkspaceWindow](Views/WorkspaceWindow.axaml) | [WorkspaceViewModel](ViewModels/WorkspaceViewModel.cs) |
| Filtered table with inline details and bulk actions | [WorkItemsView](Views/WorkItemsView.axaml) | [WorkItemsViewModel](ViewModels/WorkItemsViewModel.cs) |
| Preferences with a live theme selector and a switch | [SettingsView](Views/SettingsView.axaml) | [SettingsViewModel](ViewModels/SettingsViewModel.cs) |

Run from the repository root using the library checkout.

~~~sh
dotnet run --project samples/Alder.Avalonia.Scenarios
~~~

To try the same sample in another workspace, copy this project folder and set `AlderPackageVersion` to use the 2.0.1 NuGet package.

~~~sh
dotnet run --project Alder.Avalonia.Scenarios -p:AlderPackageVersion=2.0.1
~~~

For a local source reference, set `AlderProject` to the full path of its `Alder.Avalonia.csproj`.

- Resize below 768 DIP and use the navigation toggle to switch pages. Selecting a different route closes the drawer.
- Select one work item to see its details and select several to use the bulk action. Filter by Open and complete the selected records to see them leave the filtered view. Clear the filters to see them with the new status.
- Open Settings and change the theme. Return to Work items and check that the current filter remains. The sample keeps its data and preferences in memory.

[Scenario selection guide](../../docs/SCENARIOS.md) · [Setting up another workspace](../../docs/AI-USAGE.md)
