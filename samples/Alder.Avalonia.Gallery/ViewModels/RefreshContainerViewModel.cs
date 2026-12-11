using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class RefreshContainerViewModel : GalleryViewModel
{
    private int refreshCount;

    public IReadOnlyList<string> Activity => Enumerable.Range(1, 18)
        .Select(index => Text($"ScrollShadowNote{(index - 1) % 7 + 1}"))
        .ToArray();

    public string LastRefresh => refreshCount == 0 ? Text("RefreshExampleHint") : Format("RefreshExampleCount", refreshCount);

    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(700, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        refreshCount++;
        this.RaisePropertyChanged(nameof(LastRefresh));
    }
}
