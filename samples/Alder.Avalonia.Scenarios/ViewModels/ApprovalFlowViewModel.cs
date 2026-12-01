using System.Windows.Input;
using Alder.Avalonia.Controls;

namespace AlderScenarioApp.ViewModels;

public sealed class ApprovalFlowViewModel : ViewModel
{
    private AlderWorkflowDefinition? workflow;
    private string? savedJson;

    public ApprovalFlowViewModel()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Request", 60, 80);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Finish", 360, 80);
        workflow = new(Guid.NewGuid(), "Request workflow", [start, end], [new(start.Id, WorkflowRoute.Next, end.Id)]);
        Save = new SampleCommand(parameter =>
        {
            if (parameter is AlderWorkflowDefinition snapshot)
                SavedJson = snapshot.ToJson();
        });
    }

    public AlderWorkflowDefinition? Workflow { get => workflow; set => Set(ref workflow, value); }
    public string? SavedJson { get => savedJson; private set => Set(ref savedJson, value); }
    public ICommand Save { get; }
}
