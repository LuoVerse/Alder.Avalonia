# 图表、指标与仪表盘状态

[English](charts-and-metrics.md) · **简体中文** · [场景总览](../SCENARIOS.zh-CN.md)

先确定用户要比较什么，再映射到图表的数据模型。明确单位、时间范围和缺失值，使图表与指标摘要一致。

## 按比较目的选择图表

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 查看随时间或顺序类别变化的趋势 | 趋势和多序列用 `AlderLineChart`。强调量级或堆叠总量时用 `AlderAreaChart`。各序列使用同一类别顺序，并用空值表示缺数。 | [Line Chart](../../samples/Alder.Avalonia.Gallery/Views/LineChartExample.axaml) · [Area Chart](../../samples/Alder.Avalonia.Gallery/Views/AreaChartExample.axaml) |
| 比较离散类别 | 用 `AlderBarChart`。标签较长时优先横条。并排比较多个序列用分组条，兼顾总量和组成时用堆叠条。 | [Bar Chart](../../samples/Alder.Avalonia.Gallery/Views/BarChartExample.axaml) |
| 在相同类别上同时展示量级和趋势 | 混合柱、线或面积序列用 `AlderComposedChart`。单位确实不同时再用副轴，并标明两轴刻度。 | [Composed Chart](../../samples/Alder.Avalonia.Gallery/Views/ComposedChartExample.axaml) |
| 展示占比或各自目标的完成程度 | 同一整体的份额用 `AlderPieChart`。各圆环分别表示自己的当前值和最大值时用 `AlderRadialChart`。 | [Pie Chart](../../samples/Alder.Avalonia.Gallery/Views/PieChartExample.axaml) · [Radial Chart](../../samples/Alder.Avalonia.Gallery/Views/RadialChartExample.axaml) |
| 比较多维度的数据轮廓 | 量纲可对齐且重视多维轮廓时用 `AlderRadarChart`。需要精确比较某个类别时用条形图。 | [Radar Chart](../../samples/Alder.Avalonia.Gallery/Views/RadarChartExample.axaml) · [Bar Chart](../../samples/Alder.Avalonia.Gallery/Views/BarChartExample.axaml) |
| 查看某个类别的精确值 | 用图表提示及 `TooltipTemplate` 展示类别、各序列和单位。共用提示样式用 `AlderChartTooltip`。重要数据应能从文本或表格中读取。 | [Chart Tooltip](../../samples/Alder.Avalonia.Gallery/Views/ChartTooltipExample.axaml) |

## 汇总数值与状态

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 展示一个核心指标或一组相关指标 | 指标与名称的组合用 `AlderKpi` 或 `AlderKpiGroup`。紧凑的变化趋势用 `AlderTrendChip`。独立数值需要按单位或语言格式化时用 `AlderNumberValue`。 | [KPI](../../samples/Alder.Avalonia.Gallery/Views/KpiExample.axaml) · [Trend Chip](../../samples/Alder.Avalonia.Gallery/Views/TrendChipExample.axaml) · [Number Value](../../samples/Alder.Avalonia.Gallery/Views/NumberValueExample.axaml) |
| 展示使用量与容量的关系 | 存储用量等带范围的测量值用 `AlderMeter`。正在运行的操作完成到哪一步，用进度指示控件。 | [Meter](../../samples/Alder.Avalonia.Gallery/Views/MeterExample.axaml) · [Progress Bar](../../samples/Alder.Avalonia.Gallery/Views/ProgressBarExample.axaml) |

[图表接入指南](../guides/charts.zh-CN.md) · [数据与仪表盘场景](../scenarios/data-and-content.zh-CN.md)
