using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Alder.Avalonia.Controls;

/// <summary>Selects the encoding used by <see cref="AlderBarcode"/>.</summary>
public enum AlderBarcodeFormat
{
    /// <summary>Encodes printable ASCII for labels such as warehouse and stock identifiers.</summary>
    Code128,
    /// <summary>Encodes a GTIN with a calculated or validated check digit.</summary>
    Ean13
}

/// <summary>Displays a Code 128 or EAN-13 barcode with optional human-readable text.</summary>
public sealed class AlderBarcode : TemplatedControl, ICodeDisplay
{
    /// <summary>Identifies the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<AlderBarcode, string?>(nameof(Value));

    /// <summary>Identifies the <see cref="Format"/> property.</summary>
    public static readonly StyledProperty<AlderBarcodeFormat> FormatProperty =
        AvaloniaProperty.Register<AlderBarcode, AlderBarcodeFormat>(nameof(Format));

    /// <summary>Identifies the <see cref="ShowText"/> property.</summary>
    public static readonly StyledProperty<bool> ShowTextProperty =
        AvaloniaProperty.Register<AlderBarcode, bool>(nameof(ShowText), true);

    /// <summary>Identifies the read-only <see cref="Status"/> property.</summary>
    public static readonly DirectProperty<AlderBarcode, AlderCodeStatus> StatusProperty =
        AvaloniaProperty.RegisterDirect<AlderBarcode, AlderCodeStatus>(nameof(Status), code => code.Status);

    private AlderCodePresenter? presenter;
    private CodeEncoding encoding;
    private AlderCodeStatus status;

    /// <summary>Initializes an empty barcode.</summary>
    public AlderBarcode() => CodeDisplayState.Apply(PseudoClasses, status);

    /// <summary>Gets or sets the text to encode. EAN-13 accepts 12 digits or 13 digits with a valid checksum.</summary>
    public string? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <summary>Gets or sets the barcode format. The default is Code 128.</summary>
    public AlderBarcodeFormat Format { get => GetValue(FormatProperty); set => SetValue(FormatProperty, value); }

    /// <summary>Gets or sets whether the encoded value appears below the bars. The default is true.</summary>
    public bool ShowText { get => GetValue(ShowTextProperty); set => SetValue(ShowTextProperty, value); }

    /// <summary>Gets the encoding and fit status for the current layout.</summary>
    public AlderCodeStatus Status => status;

    CodeEncoding ICodeDisplay.Encoding => encoding;
    Size ICodeDisplay.PreferredContentSize => new(318, ShowText ? 102 : 82);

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
        if (change.Property == ValueProperty || change.Property == FormatProperty)
        {
            encoding = CodeEncoder.EncodeBarcode(Value, Format);
            SetStatus(encoding.Status);
            PseudoClasses.Set(":checksum-error", encoding.HasChecksumError);
        }
        if (change.Property == ValueProperty || change.Property == FormatProperty || change.Property == ShowTextProperty)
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
