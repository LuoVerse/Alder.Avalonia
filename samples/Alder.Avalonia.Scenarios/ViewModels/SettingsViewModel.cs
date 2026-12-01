using Avalonia.Styling;

namespace AlderScenarioApp.ViewModels;

public sealed record ThemeChoice(string Key, string Label, ThemeVariant Variant);

public sealed class SettingsViewModel : ViewModel
{
    private ThemeChoice selectedTheme;
    private bool taskReminders = true;

    public SettingsViewModel() => selectedTheme = Themes[0];

    public IReadOnlyList<ThemeChoice> Themes { get; } =
    [
        new("system", "System", ThemeVariant.Default),
        new("light", "Light", ThemeVariant.Light),
        new("dark", "Dark", ThemeVariant.Dark)
    ];

    public ThemeChoice SelectedTheme
    {
        get => selectedTheme;
        set
        {
            if (value is not null && Set(ref selectedTheme, value))
                Notify(nameof(RequestedTheme));
        }
    }

    public ThemeVariant RequestedTheme => SelectedTheme.Variant;

    public bool TaskReminders
    {
        get => taskReminders;
        set => Set(ref taskReminders, value);
    }
}
