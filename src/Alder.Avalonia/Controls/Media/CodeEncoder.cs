using System.Text;
using ZXing;
using ZXing.Common;
using ZXing.OneD;
using ZXing.QrCode;
using ZXing.QrCode.Internal;

namespace Alder.Avalonia.Controls;

/// <summary>Describes the current value and available drawing space of a code control.</summary>
public enum AlderCodeStatus
{
    /// <summary>The value is null or empty.</summary>
    Empty,
    /// <summary>The value cannot be encoded in the selected format.</summary>
    Invalid,
    /// <summary>The allocated size cannot fit the symbol and its quiet zones at the current render scale.</summary>
    TooSmall,
    /// <summary>The value can be drawn at the current size.</summary>
    Ready
}

internal sealed record CodeSymbol(BarcodeFormat Format, string Text, BitMatrix Bits, int FirstBar = 0);
internal readonly record struct CodeEncoding(AlderCodeStatus Status, CodeSymbol? Symbol = null, bool HasChecksumError = false);

internal static class CodeEncoder
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private static readonly CodeEncoding Invalid = new(AlderCodeStatus.Invalid);

    public static CodeEncoding EncodeQr(string? value)
    {
        if (string.IsNullOrEmpty(value)) return default;
        // Numeric data has the largest capacity across QR formats.
        if (value.Length > 7089) return Invalid;
        try
        {
            StrictUtf8.GetByteCount(value);
            var bits = new QRCodeWriter().encode(value, BarcodeFormat.QR_CODE, 0, 0, new Dictionary<EncodeHintType, object>
            {
                [EncodeHintType.MARGIN] = 4,
                [EncodeHintType.CHARACTER_SET] = "UTF-8",
                [EncodeHintType.ERROR_CORRECTION] = ErrorCorrectionLevel.M
            });
            return new(AlderCodeStatus.Ready, new(BarcodeFormat.QR_CODE, value, bits));
        }
        catch (Exception ex) when (ex is ArgumentException or WriterException)
        {
            return Invalid;
        }
    }

    public static CodeEncoding EncodeBarcode(string? value, AlderBarcodeFormat format)
    {
        if (string.IsNullOrEmpty(value)) return default;
        try
        {
            return format switch
            {
                AlderBarcodeFormat.Code128 when value.All(c => c is >= ' ' and <= '~') =>
                    EncodeBars(new Code128Writer(), BarcodeFormat.CODE_128, value),
                AlderBarcodeFormat.Ean13 when (value.Length is 12 or 13) && value.All(char.IsAsciiDigit) =>
                    EncodeEan13(value),
                _ => Invalid
            };
        }
        catch (Exception ex) when (ex is ArgumentException or WriterException)
        {
            return Invalid;
        }
    }

    private static CodeEncoding EncodeEan13(string value)
    {
        int sum = 0;
        for (int i = 0; i < 12; i++)
            sum += (value[i] - '0') * (i % 2 == 0 ? 1 : 3);
        char checkDigit = (char)('0' + (10 - sum % 10) % 10);
        if (value.Length == 13 && value[12] != checkDigit)
            return new(AlderCodeStatus.Invalid, HasChecksumError: true);
        if (value.Length == 12) value += checkDigit;
        return EncodeBars(new EAN13Writer(), BarcodeFormat.EAN_13, value);
    }

    private static CodeEncoding EncodeBars(Writer writer, BarcodeFormat format, string value)
    {
        // Reserve 11 quiet modules at each end, including the wider left quiet zone for EAN-13.
        var bits = writer.encode(value, format, 0, 1, new Dictionary<EncodeHintType, object>
        {
            [EncodeHintType.MARGIN] = 11
        });
        int first = 0;
        while (first < bits.Width && !bits[first, 0]) first++;
        return first < bits.Width ? new(AlderCodeStatus.Ready, new(format, value, bits, first)) : Invalid;
    }
}
