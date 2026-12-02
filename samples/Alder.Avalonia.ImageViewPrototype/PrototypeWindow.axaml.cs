using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;

namespace Alder.Avalonia.ImageViewPrototype;

public partial class PrototypeWindow : Window
{
    private readonly record struct Photo(string Title, string FileName, string Description);
    private static readonly Photo[] Photos =
    [
        new("牛油果", "avocado.jpeg", "粉色背景上的半颗牛油果"),
        new("樱桃", "cherries.jpeg", "浅绿色背景上的一对红樱桃"),
        new("橙子", "oranges.jpeg", "蓝色背景上的橙片与冰块")
    ];

    private readonly Bitmap[] _bitmaps;
    private readonly Border[] _thumbnailRings = new Border[Photos.Length];
    private int _index;
    private bool _immersive;
    private IInputElement? _previousFocus;

    public PrototypeWindow()
    {
        InitializeComponent();
        _bitmaps = Photos.Select(photo => LoadBitmap(photo.FileName)).ToArray();

        for (int index = 0; index < Photos.Length; index++)
            AddThumbnail(index);

        MotionSwitch.IsCheckedChanged += (_, _) => SetMotionPreference();
        Viewport.ViewChanged += (_, _) => UpdateZoomControls();
        ScalingChanged += (_, _) => Viewport.ResizeView();
        ActualThemeVariantChanged += (_, _) => UpdateThemeButton();
        SelectImage(0, animate: false);
        UpdateThemeButton();
        Closed += (_, _) =>
        {
            foreach (var bitmap in _bitmaps) bitmap.Dispose();
        };
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || (e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta)) != 0) return;

        switch (e.Key)
        {
            case Key.Left: MoveSelection(-1); break;
            case Key.Right: MoveSelection(1); break;
            case Key.Add:
            case Key.OemPlus: Viewport.ZoomBy(1.25); break;
            case Key.Subtract:
            case Key.OemMinus: Viewport.ZoomBy(0.8); break;
            case Key.D0:
            case Key.NumPad0: Viewport.Fit(); break;
            case Key.D1:
            case Key.NumPad1: Viewport.ActualSize(); break;
            case Key.F: SetImmersive(!_immersive, NavigationMethod.Tab); break;
            case Key.Escape when _immersive: SetImmersive(false, NavigationMethod.Tab); break;
            default: return;
        }

        e.Handled = true;
    }

    private static Bitmap LoadBitmap(string fileName)
    {
        using var stream = AssetLoader.Open(new Uri($"avares://Alder.Avalonia.ImageViewPrototype/Assets/{fileName}"));
        return new Bitmap(stream);
    }

    private void AddThumbnail(int index)
    {
        var photo = Photos[index];
        var rounded = new Border
        {
            CornerRadius = new CornerRadius(9),
            ClipToBounds = true,
            Child = new Image { Source = _bitmaps[index], Stretch = Stretch.UniformToFill }
        };
        var ring = new Border
        {
            Classes = { "thumb-ring" },
            BorderThickness = new Thickness(2),
            Padding = new Thickness(2),
            CornerRadius = new CornerRadius(12),
            Width = 68,
            Height = 50,
            Child = rounded
        };
        var button = new AlderButton
        {
            Variant = ButtonVariant.Ghost,
            CornerRadius = new CornerRadius(13),
            Padding = new Thickness(0),
            Content = ring
        };
        ToolTip.SetTip(button, photo.Title);
        button.Click += (_, _) => SelectImage(index, animate: true);
        _thumbnailRings[index] = ring;
        Thumbnails.Children.Add(button);
    }

    private void SelectImage(int index, bool animate)
    {
        if (animate && index == _index) return;
        _index = index;
        var photo = Photos[index];
        var bitmap = _bitmaps[index];

        ImageTitle.Text = photo.Title;
        ImageDetails.Text = $"{photo.FileName}  ·  {bitmap.PixelSize.Width} × {bitmap.PixelSize.Height} px";
        ImageCount.Text = $"{index + 1} / {Photos.Length}";
        PreviousButton.IsEnabled = index > 0;
        NextButton.IsEnabled = index < Photos.Length - 1;
        for (int i = 0; i < Photos.Length; i++)
        {
            _thumbnailRings[i].Classes.Set("selected", i == index);
            AutomationProperties.SetName(Thumbnails.Children[i],
                i == index ? $"{Photos[i].Title}，当前图片" : Photos[i].Title);
        }

        Viewport.ShowImage(bitmap, photo.Description, animate);
    }

    private void UpdateZoomControls()
    {
        ZoomLabel.Text = $"{Viewport.Scale * 100:0}%";
        ZoomOut.IsEnabled = Viewport.Scale > Viewport.FitScale + 0.00001;
        ZoomIn.IsEnabled = Viewport.Scale < 4;
        FitButton.Classes.Set("selected", Viewport.IsFit);
        ActualButton.Classes.Set("selected", !Viewport.IsFit && Math.Abs(Viewport.Scale - 1) < 0.00001);
    }

    private void MoveSelection(int delta)
    {
        var next = Math.Clamp(_index + delta, 0, Photos.Length - 1);
        SelectImage(next, animate: true);
    }

    private void SetImmersive(bool value, NavigationMethod method)
    {
        var previousBounds = Viewport.ImageBounds;
        var previousPosition = Viewport.TranslatePoint(previousBounds.Position, this);
        if (value) _previousFocus = FocusManager?.GetFocusedElement();
        _immersive = value;
        PageHeader.IsVisible = ImageHeader.IsVisible = HelpText.IsVisible = !value;
        Shell.Margin = value ? new Thickness(0) : new Thickness(28, 24);
        Shell.MaxWidth = value ? double.PositiveInfinity : 1160;
        Shell.RowSpacing = value ? 0 : 14;
        Card.CornerRadius = value ? new CornerRadius(0) : new CornerRadius(20);
        Card.BorderThickness = value ? new Thickness(0) : new Thickness(1);
        Card.Padding = value ? new Thickness(0, 0, 0, 10) : new Thickness(12);
        Stage.CornerRadius = value ? new CornerRadius(0) : new CornerRadius(14);
        ViewportClip.CornerRadius = value ? new CornerRadius(0) : new CornerRadius(14, 14, 0, 0);
        UpdateButton(ExpandButton, value ? "RestoreIcon" : "ExpandIcon",
            value ? "退出沉浸预览" : "进入沉浸预览", value ? "Esc" : "F");
        UpdateLayout();
        if (previousPosition is { } position && this.TranslatePoint(position, Viewport) is { } local)
            Viewport.AnimateLayoutFrom(new Rect(local, previousBounds.Size));

        if (!value && _previousFocus is { } previous)
            previous.Focus(method);
        else if (method != NavigationMethod.Pointer)
            ExpandButton.Focus(method);

        if (!value) _previousFocus = null;
    }

    private void SetMotionPreference()
    {
        var reduced = MotionSwitch.IsChecked == true;
        AlderMotion.SetReduced(this, reduced);
        if (reduced) Viewport.CompleteMotion();
    }

    private void ToggleTheme(object? sender, RoutedEventArgs e) =>
        RequestedThemeVariant = ActualThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;

    private void UpdateThemeButton()
    {
        var dark = ActualThemeVariant == ThemeVariant.Dark;
        var icon = dark ? "AlderIconSun" : "AlderIconMoon";
        if (this.TryFindResource(icon, out var value))
            ThemeButton.Icon = value as Geometry;
        var action = dark ? "切换浅色主题" : "切换深色主题";
        ToolTip.SetTip(ThemeButton, action);
        AutomationProperties.SetName(ThemeButton, action);
    }

    private void UpdateButton(AlderButton button, string icon, string label, string key)
    {
        button.Icon = (Geometry?)Resources[icon];
        AutomationProperties.SetName(button, label);
        ToolTip.SetTip(button, $"{label}（{key}）");
    }

    private void ToggleImmersive(object? sender, RoutedEventArgs e) =>
        SetImmersive(!_immersive, ExpandButton.IsKeyboardFocusWithin ? NavigationMethod.Tab : NavigationMethod.Pointer);

    private void FitImage(object? sender, RoutedEventArgs e) => Viewport.Fit();
    private void ShowActualSize(object? sender, RoutedEventArgs e) => Viewport.ActualSize();
    private void ZoomInImage(object? sender, RoutedEventArgs e) => Viewport.ZoomBy(1.25);
    private void ZoomOutImage(object? sender, RoutedEventArgs e) => Viewport.ZoomBy(0.8);
    private void PreviousImage(object? sender, RoutedEventArgs e) => MoveSelection(-1);
    private void NextImage(object? sender, RoutedEventArgs e) => MoveSelection(1);
}
