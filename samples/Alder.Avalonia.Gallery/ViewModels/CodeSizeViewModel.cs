using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class CodeSizeViewModel(double width, double height) : GalleryViewModel
{
    public double Width { get => field; set => this.RaiseAndSetIfChanged(ref field, value); } = width;
    public double Height { get => field; set => this.RaiseAndSetIfChanged(ref field, value); } = height;
}
