using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Alder.Avalonia.Controls;

/// <summary>Displays a scannable QR code on a light surface in either theme.</summary>
public sealed class AlderQrCode : TemplatedControl, ICodeDisplay
{
    /// <summary>Identifies the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<AlderQrCode, string?>(nameof(Value));

    /// <summary>Identifies the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<AlderSize> SizeProperty =
        AvaloniaProperty.Register<AlderQrCode, AlderSize>(nameof(Size), AlderSize.Medium);

    /// <summary>Identifies the read-only <see cref="Status"/> property.</summary>
    public static readonly DirectProperty<AlderQrCode, AlderCodeStatus> StatusProperty =
        AvaloniaProperty.RegisterDirect<AlderQrCode, AlderCodeStatus>(nameof(Status), code => code.Status);

    private AlderCodePresenter? presenter;
    private CodeEncoding encoding;
    private AlderCodeStatus status;

    /// <summary>Initializes an empty QR code.</summary>
    public AlderQrCode() => CodeDisplayState.Apply(PseudoClasses, status);

    /// <summary>Gets or sets the UTF-8 text or URL to encode. Null or empty values show the empty state.</summary>
    public string? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <summary>Gets or sets the preferred square size. Explicit Width and Height override this preference.</summary>
    public AlderSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    /// <summary>Gets the encoding and fit status for the current layout.</summary>
    public AlderCodeStatus Status => status;

    CodeEncoding ICodeDisplay.Encoding => encoding;
    bool ICodeDisplay.ShowText => false;
    Size ICodeDisplay.PreferredContentSize
    {
        get
        {
            double side = Size switch
            {
                AlderSize.Small => 110,
                AlderSize.Large => 174,
                _ => 142
            };
            return new(side, side);
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        presenter = e.NameScope.Find<AlderCodePresenter>("PART_Code");
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            encoding = CodeEncoder.EncodeQr(Value);
            SetStatus(encoding.Status);
        }
        if (change.Property == ValueProperty || change.Property == SizeProperty)
            presenter?.Refresh();
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new CodeAutomationPeer(this);

    void ICodeDisplay.SetStatus(AlderCodeStatus value) => SetStatus(value);

    private void SetStatus(AlderCodeStatus value)
    {
        if (SetAndRaise(StatusProperty, ref status, value))
            CodeDisplayState.Apply(PseudoClasses, value);
    }
}
