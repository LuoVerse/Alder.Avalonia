using Alder.Avalonia.Gallery.Controls;
using Alder.Avalonia.Gallery.ViewModels;
using Avalonia.Controls;

namespace Alder.Avalonia.Gallery.Views;

public partial class DateTimePickerExample : UserControl
{
    public DateTimePickerExample()
    {
        InitializeComponent();
        DataContext = new DateTimePickerViewModel();
        ExampleSource.AttachFiles(SampleDateTimePicker, this);
    }
}
