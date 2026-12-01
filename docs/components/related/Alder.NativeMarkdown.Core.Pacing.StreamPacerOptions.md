# Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Pacing`

## Properties / 属性

- `int BypassThreshold` 积压超过这个字符数时直接放出（例如一次性粘贴的大段文本）。
- [`Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions Default`](Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions.md)
- `TimeSpan MaxDrain`
- `TimeSpan MaxLag` 任何字符从到达到显示的最长等待时间。
- `TimeSpan MinDrain` 流结束后放完剩余积压的时间范围。
- [`Alder.NativeMarkdown.Core.Pacing.PacingPreset Preset`](Alder.NativeMarkdown.Core.Pacing.PacingPreset.md)
- `int RevealHistory` 记录显示时间的最近批次数（每次 Tick 放出的一批文本为一个批次，供渐显动画使用）。
- `bool SkipCompletedBlocks` 积压中已经包含完整的块（遇到空行）时，直接放出到最后一个空行，只对最后一个未完成的块做逐字平滑。 适合网络突发很大的情况（例如恢复连接后一次到达多个段落）。默认关闭。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions <Clone>$()`](Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions? other)`](Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions.md)
