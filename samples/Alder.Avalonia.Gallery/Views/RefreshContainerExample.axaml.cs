using Avalonia.Controls;
using Avalonia.Interactivity;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.ViewModels;

namespace Alder.Avalonia.Gallery.Views;

public partial class RefreshContainerExample : UserControl
{
    public RefreshContainerExample() => InitializeComponent();

    private void RefreshClicked(object? sender, RoutedEventArgs e) => ActivityRefresh.RequestRefresh();

    private async void RefreshRequested(object? sender, AlderRefreshRequestedEventArgs e)
    {
        if (DataContext is not RefreshContainerViewModel model) return;
        var deferral = e.GetDeferral();
        try
        {
            await model.RefreshAsync(e.CancellationToken);
        }
        catch (OperationCanceledException) when (e.CancellationToken.IsCancellationRequested) { }
        finally
        {
            deferral.Complete();
        }
    }
}
