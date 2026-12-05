# Feedback integration

**English** · [简体中文](feedback.zh-CN.md)

Choose feedback by what happened, where the user can act, and how long the message must remain useful. Derive visibility and text from actual data and request status. Keep critical information readable in text and available to keyboard and assistive technology users.

| State | Prefer | Bind or supply |
| --- | --- | --- |
| First load with a predictable layout | `AlderSkeleton` in the content region. Use `AlderSpinner` for a compact wait or `AlderLoader` for a dedicated loading view. | Visibility from the initial loading state. Keep an explicit loading label when the context does not explain the wait. |
| Refresh while previous results are still useful | Keep the results visible and show local activity with `AlderButton.IsPending` or a compact spinner. | Bind pending to the active request and guard against duplicate commands. |
| Transfer or job with measurable progress | `AlderProgressBar` for a row or panel and `AlderProgressCircle` for a compact circular indicator. | Set `Minimum`, `Maximum`, and `Value` in the same units. For unknown progress, use `IsIndeterminate` without reporting a made-up percentage. |
| Capacity or utilization | `AlderMeter`, such as used storage out of total capacity. | Keep the measurement, limits, unit, and any warning threshold in application data. |
| Successful query with no rows | `AlderEmptyState` with a relevant action, such as clearing filters or creating a first item. | Derive visibility from a completed successful request and zero results. Set `Title` and `Description`, and use its content for the action. |
| Validation failure near a field | `AlderTextField` validation or `AlderFieldError` connected to a standalone control. | Use `INotifyDataErrorInfo` for business validation or the field's public error properties. Submit via `AlderForm.Submit` to focus the first invalid field. |
| Recoverable operation error, permission issue, or blocker | `AlderAlert` near the affected region. | Bind `Title`, `Description`, visibility, and any retry or recovery command in its `Actions` slot. Include actionable text along with the severity color. |
| Brief success or non-blocking outcome | `Toast.Show` on the owner window. | Trigger once after the outcome. Keep essential instructions or required actions in the page or a dialog. |
| Decision needed before proceeding | `MessageBox.ShowAsync` for a standard decision. Use `Dialog.ShowModalAsync` for structured input. | Await the result before committing. Keep the draft available if the user cancels. |

[Feedback scenarios](../scenarios/actions-and-feedback.md#request-and-result-states) · [Field and form guide](forms.md) · [Dialog host setup](navigation-and-actions.md#dialog-drawer-sheet-and-menus)

## Drive the view from one request lifecycle

1. On initial load, mark the region loading before awaiting the request.
2. When the current request completes, choose results, empty results, or error. When keeping stale results on refresh failure, show the error by the retained data and leave retry available.
3. For out-of-order asynchronous searches, cancel or ignore obsolete results before publishing new state. When the view closes, cancel or detach work as the app requires.
4. For a save, keep the draft on failure. Clear the pending flag in every path and publish success only after the application confirms the operation. In a form, use the built-in validation path first.

Use one user-facing announcement for a given outcome when appropriate. Give icon-only actions accessible names. Keep loading and failure distinguishable when reduced motion is enabled and when color is unavailable. [MVVM form example](mvvm-integration.md#copy-a-validated-save-form) · [Reduced motion](motion.md#wire-the-reduced-motion-preference)

## Resolve the toast host

`Toast.Show` is a UI-thread call. Pass a control already attached to the intended window as `owner` so the app can address the right host when multiple windows are open. `AlderWindow` supplies a default host when opened. For another window with an overlay layer, register its host after the window opens with `Toast.Register(topLevel)`, and call `Unregister()` on the returned host when it closes. For a named host, pass the same `hostId` when registering and showing a toast.

~~~csharp
using Alder.Avalonia.Controls;
using Avalonia.Controls;

static ToastHandle ShowSaved(Control owner) =>
    Toast.Show(new ToastOptions("Preferences saved") { Variant = ToastVariant.Success }, owner);
~~~

For a toast that tracks a background operation, keep the returned `ToastHandle`; `TryUpdate` replaces a still-active toast and restarts its duration. `Completion` reports why the notification closed. The application task still determines whether the operation succeeded. In MVVM, call this through a view or notification presenter that has the correct owner control. [Toast source](../../src/Alder.Avalonia/Controls/Overlays/Toast.cs) · [Toast usage and host examples](../../samples/Alder.Avalonia.Gallery/ViewModels/ToastViewModel.cs)

## Notification center and window notifications

Bind `AlderNotificationCenter.ItemsSource` to an observable collection of `AlderNotificationItem` in display order. Items provide a title, description, group heading, time, severity, and optional command. Opening an item marks it read and invokes its command. The unread filter and Mark all as read use the same items. The application can persist `IsRead` and supply an `OpenInboxCommand` for a full history page.

`AlderWindowNotification.Show` displays a compact 304 DIP message. `NotificationType` selects its icon and color. Plain text appears as a title and message. Use `WindowNotificationOptions.Content` and optionally `ContentTemplate` to provide the body for a rich notification.

~~~csharp
using Alder.Avalonia.Controls;
using Avalonia.Controls.Notifications;

var handle = AlderWindowNotification.Show("Build failed", NotificationType.Error,
    "The Gallery preview could not be built.", new WindowNotificationOptions
    {
        Owner = ownerControl,
        Key = "gallery-build",
        Position = NotificationPosition.BottomRight
    });
handle.TryUpdate("Build completed", NotificationType.Success);
~~~

The default position is `BottomRight`. All six `NotificationPosition` values are supported. The default `Expiration` is zero, which keeps the message until dismissal. A handle or a repeated key updates a visible message in its existing slot. The default limit is three messages per position. Set `this.WindowNotification.MaxCount = 5` on an `AlderWindow`, bind its `WindowNotificationMaxCount` property, or call `AlderWindowNotification.SetMaxCount(5, owner: ownerControl)`. At the limit, each new message enters while the oldest at that position exits with `ToastCloseReason.Evicted`. Lowering the limit dismisses the oldest excess messages. As a new message enters, existing messages slide down from a top anchor or up from a bottom anchor. The stack closes the gap on dismissal. Reduced motion settles the stack immediately. `Close` and `CloseAll` dismiss the window messages. The inbox remains available with the application's read state.

An `AlderWindow` mounts and disposes its host automatically. With a single-view host, call `AlderWindowNotification.Register(topLevel)` after attaching the view. Set `Owner` explicitly when routing a message to a particular window. [Gallery examples](../../samples/Alder.Avalonia.Gallery/Views/NotificationCenterExample.axaml)
