# Motion integration

**English** · [简体中文](motion.zh-CN.md)

Keep the control's built-in motion as the starting point. Match the animation to a state change the user can understand. Put the committed state in the ViewModel and let the view play the transition. A change in duration, reduced motion, or an interrupted transition should leave the same committed state.

| User action | Prefer | Integration point |
| --- | --- | --- |
| Press and release a command | The default `AlderButton` behavior. Add `AlderPressableFeedback` only for a deliberate extra cue. | `AlderButton.Feedback` with `Effects="Highlight"` for a tint. Use `Ripple` or `SpringScale` when feedback needs to follow a press. Preserve the normal command and focus. |
| Confirm by holding | `AlderPressableFeedback` with `HoldConfirm` when deliberate holding is part of the interaction. | Use the Gallery's hold example. Bind a single execution path and test early release and keyboard activation. |
| Follow asynchronous work | Publish pending, measured progress, and completion from the operation. | `AlderButton.IsPending`, a spinner, or a progress indicator represents business state. The `ProgressFeedback` press effect is a click-driven sweep. |
| Replace a page, step, or detail | `AlderTransitioningContentControl`. | `CrossFade` for a neutral replacement and `Slide` when direction matters. Set `IsTransitionReversed` before changing `Content`. |
| Expand, open, or browse in place | Use the motion on the chosen control, such as AppLayout, Disclosure, menus, dialogs, Carousel, or Image View. | Bind the selected or open state. For dragging, track the user's action; update the domain state using the control's commit or request contract. |
| Show a continuous placeholder | `AlderSkeleton` for structure. `AlderTextShimmer` can cue temporary text. | Remove the placeholder from the visible state when data or an error arrives. Check the experience with reduced motion enabled. |

[Pressable feedback](../../samples/Alder.Avalonia.Gallery/Views/PressableFeedbackExample.axaml) · [Page transitions](../../samples/Alder.Avalonia.Gallery/Views/TransitioningContentExample.axaml) · [Image view](../../samples/Alder.Avalonia.Gallery/Views/ImageViewExample.axaml) · [Skeleton](../../samples/Alder.Avalonia.Gallery/Views/SkeletonExample.axaml)

[Find the version’s control themes and transition conditions](../components/themes.md). The camera movement in FlyTo checks reduced motion in [AlderMap.cs](../../src/Alder.Avalonia/Controls/DataDisplay/AlderMap.cs). Cluster transitions use [AlderMapClusters.cs](../../src/Alder.Avalonia/Controls/DataDisplay/AlderMapClusters.cs).

Select and Autocomplete show their lists at the final placement from the first visible frame. A standard Select lays out short text lists in a temporary overlay host during hover or keyboard focus. The preparation keeps the picker closed. Autocomplete shows the popup search field’s focus outline as soon as the field gains focus. The picker popup fades out on dismissal when motion is enabled. Dropdown starts its fade with the first composited frame at its final size and position. Reduced motion shows or hides the surface immediately.

## Wire the reduced-motion preference

`AlderMotion.Reduced` is an inheritable attached property. Bind it on a window or layout root to a notifying Boolean preference, or call `AlderMotion.SetReduced(root, value)` when the host supplies it. The host decides how to load any user or system preference. If an overlay has a separate host, verify the effective preference there. App-authored Avalonia animations must honor the same preference through their own styles or code.

Here `ReduceMotion` is a writeable Boolean, `IsNavigatingBack` a Boolean set before replacing `CurrentPage`, and `CurrentPage` the current page data or content. Declare the `alder` namespace and the ViewModel's `x:DataType` on the containing view. Use an appropriate data template for page objects.

~~~xml
<StackPanel alder:AlderMotion.Reduced="{CompiledBinding ReduceMotion}" Spacing="12">
  <alder:AlderSwitch Content="Reduce motion"
                     IsChecked="{CompiledBinding ReduceMotion, Mode=TwoWay}" />
  <alder:AlderTransitioningContentControl Content="{CompiledBinding CurrentPage}"
                                         IsTransitionReversed="{CompiledBinding IsNavigatingBack}"
                                         Transition="Slide" MinHeight="120" />
</StackPanel>
~~~

The first content is displayed immediately. Built-in transitions have default durations from 180 to 300 ms. `Duration` can override the timing. `Transition="None"` or a zero duration switches immediately. Reduced motion uses a crossfade of at most 120 ms for the built-in animated transitions. Other controls may skip their optional transition entirely. Preserve focus and final state in both modes. [Motion preference source](../../src/Alder.Avalonia/Controls/AlderMotion.cs) · [Transition behavior and durations](navigation-and-actions.md#transitioning-content)

## Add feedback to an existing command

~~~xml
<alder:AlderButton Content="Refresh" Command="{CompiledBinding RefreshCommand}">
  <alder:AlderButton.Feedback>
    <alder:AlderPressableFeedback Effects="Highlight" />
  </alder:AlderButton.Feedback>
</alder:AlderButton>
~~~

In the containing view, bind `RefreshCommand` to the ViewModel's `ICommand`. Verify keyboard and pointer activation, cancellation of a press or drag, and replacement during an in-flight transition. Derive any progress or error display from the actual operation. [Feedback selection](feedback.md) · [MVVM integration](mvvm-integration.md)
