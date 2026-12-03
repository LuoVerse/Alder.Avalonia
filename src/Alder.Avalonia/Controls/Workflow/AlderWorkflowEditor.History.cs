namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private const int HistoryLimit = 50;
    private readonly List<(AlderWorkflowDefinition Before, AlderWorkflowDefinition After)> editHistory = [];
    private int historyPosition;
    private AlderWorkflowDefinition historyCurrent;
    private AlderButton undoEdit = null!;
    private AlderButton redoEdit = null!;

    private AlderWorkflowDefinition CaptureHistory() => WorkflowPersistence.Capture(workflow);

    private void ResetHistory()
    {
        editHistory.Clear();
        historyPosition = 0;
        historyCurrent = CaptureHistory();
        UpdateHistoryActions();
    }

    private void RecordHistory(AlderWorkflowDefinition snapshot)
    {
        if (historyPosition < editHistory.Count) editHistory.RemoveRange(historyPosition, editHistory.Count - historyPosition);
        editHistory.Add((historyCurrent, snapshot));
        if (editHistory.Count > HistoryLimit) editHistory.RemoveAt(0);
        historyPosition = editHistory.Count;
        historyCurrent = snapshot;
        UpdateHistoryActions();
    }

    private void UpdateHistoryActions()
    {
        undoEdit.IsEnabled = historyPosition > 0;
        redoEdit.IsEnabled = historyPosition < editHistory.Count;
    }

    private void MoveThroughHistory(int position)
    {
        if (position == historyPosition || position < 0 || position > editHistory.Count) return;
        var snapshot = position == 0 ? editHistory[0].Before : editHistory[position - 1].After;
        var selectedId = selected?.Id;
        workflow = WorkflowPersistence.Restore(snapshot);
        sources.RefreshLabels(workflow.Nodes);
        selected = workflow.Nodes.FirstOrDefault(node => node.Id == selectedId) ?? workflow.StartNode ?? workflow.Nodes.FirstOrDefault();
        advancedCondition = null;
        inspectedOutput = null;
        historyCurrent = snapshot;
        historyPosition = position;
        UpdateHistoryActions();
        UpdateWorkflowTitle();
        PublishWorkflow(recordHistory: false);
        RefreshAll();
    }
}
