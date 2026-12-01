# Charts, metrics, and dashboard indicators

**English** · [简体中文](charts-and-metrics.zh-CN.md) · [Scenario overview](../SCENARIOS.md)

Choose the comparison the user needs and map business data into the chart's input model. Keep units, date range, and missing values explicit so charts and summaries agree.

## Choose a chart by the comparison

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Read a trend over ordered categories or time | Use `AlderLineChart` for trends and multiple series. Use `AlderAreaChart` when the filled area communicates magnitude or stacked totals. Align all series with the same category order and use null for missing data. | [Line Chart](../../samples/Alder.Avalonia.Gallery/Views/LineChartExample.axaml) · [Area Chart](../../samples/Alder.Avalonia.Gallery/Views/AreaChartExample.axaml) |
| Compare discrete categories | Use `AlderBarChart`. Choose horizontal bars when labels are long. Use grouped bars for side-by-side series and stacked bars when the total and its components both matter. | [Bar Chart](../../samples/Alder.Avalonia.Gallery/Views/BarChartExample.axaml) |
| Combine volume and trend on shared categories | Use `AlderComposedChart` for mixed bar, line, or area series. Use a secondary axis only when the units require it, and label both scales. | [Composed Chart](../../samples/Alder.Avalonia.Gallery/Views/ComposedChartExample.axaml) |
| Show part-to-whole or values against separate targets | Use `AlderPieChart` for shares of a common whole. Use `AlderRadialChart` when each ring expresses its own value against its own maximum. | [Pie Chart](../../samples/Alder.Avalonia.Gallery/Views/PieChartExample.axaml) · [Radial Chart](../../samples/Alder.Avalonia.Gallery/Views/RadialChartExample.axaml) |
| Compare profiles across several dimensions | Use `AlderRadarChart` when dimensions have comparable scales and the profile shape matters. Use bars for precise category comparisons. | [Radar Chart](../../samples/Alder.Avalonia.Gallery/Views/RadarChartExample.axaml) · [Bar Chart](../../samples/Alder.Avalonia.Gallery/Views/BarChartExample.axaml) |
| Inspect exact values for a category | Use the chart's tooltip and `TooltipTemplate` to show category, series entries, and units. Use `AlderChartTooltip` for the shared presentation. Provide a textual or tabular route to essential values. | [Chart Tooltip](../../samples/Alder.Avalonia.Gallery/Views/ChartTooltipExample.axaml) |

## Summarize values and status

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Show one headline metric or a related group | Use `AlderKpi` or `AlderKpiGroup` for named metrics. Use `AlderTrendChip` for a compact change direction and `AlderNumberValue` to format a standalone number with its units or locale. | [KPI](../../samples/Alder.Avalonia.Gallery/Views/KpiExample.axaml) · [Trend Chip](../../samples/Alder.Avalonia.Gallery/Views/TrendChipExample.axaml) · [Number Value](../../samples/Alder.Avalonia.Gallery/Views/NumberValueExample.axaml) |
| Show utilization against a capacity | Use `AlderMeter` for a measurement with bounds, such as storage usage. Use a progress indicator for the completion of an ongoing operation. | [Meter](../../samples/Alder.Avalonia.Gallery/Views/MeterExample.axaml) · [Progress Bar](../../samples/Alder.Avalonia.Gallery/Views/ProgressBarExample.axaml) |

[Chart integration guide](../guides/charts.md) · [Data and dashboard scenarios](../scenarios/data-and-content.md)
