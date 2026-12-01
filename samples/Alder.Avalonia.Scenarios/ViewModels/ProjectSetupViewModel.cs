using System.Windows.Input;

namespace AlderScenarioApp.ViewModels;

public sealed class ProjectSetupViewModel : ViewModel
{
    private int activeStep;
    private string projectName = "";
    private string owner = "";

    public ProjectSetupViewModel()
    {
        NextCommand = new SampleCommand(() => ActiveStep = 1);
        BackCommand = new SampleCommand(() => ActiveStep = 0);
        FinishCommand = new SampleCommand(() => ActiveStep = 2);
    }

    public string ProjectName
    {
        get => projectName;
        set => Set(ref projectName, value ?? "");
    }

    public string Owner
    {
        get => owner;
        set => Set(ref owner, value ?? "");
    }

    public int ActiveStep
    {
        get => activeStep;
        private set
        {
            if (!Set(ref activeStep, value))
                return;

            Notify(nameof(ShowProject));
            Notify(nameof(ShowOwner));
            Notify(nameof(ShowSummary));
            Notify(nameof(Summary));
        }
    }

    public bool ShowProject => ActiveStep == 0;
    public bool ShowOwner => ActiveStep == 1;
    public bool ShowSummary => ActiveStep == 2;
    public string Summary => $"{ProjectName.Trim()} will be owned by {Owner.Trim()}.";
    public ICommand NextCommand { get; }
    public ICommand BackCommand { get; }
    public ICommand FinishCommand { get; }
}
