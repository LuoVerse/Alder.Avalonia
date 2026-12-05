#pragma warning disable CS1591 // Imported Markdown engine.
using System.Collections.Immutable;

namespace Alder.NativeMarkdown.Core.Highlighting;

/// <summary>可组合的代码高亮字体样式。</summary>
[Flags]
public enum HighlightFontStyle : byte
{
    /// <summary>使用普通字形。</summary>
    None = 0,
    /// <summary>使用粗体。</summary>
    Bold = 1,
    /// <summary>使用斜体。</summary>
    Italic = 2,
    /// <summary>添加下划线。</summary>
    Underline = 4,
    /// <summary>添加删除线。</summary>
    Strikethrough = 8,
}

/// <summary>
/// 一行中的一个着色片段。<see cref="Start"/> 相对行首；<see cref="Foreground"/> 为 0xAARRGGBB，0 表示使用默认前景色。
/// </summary>
public readonly record struct HighlightToken(int Start, int Length, uint Foreground, HighlightFontStyle Style = HighlightFontStyle.None);

/// <summary>代码高亮的明暗主题。</summary>
public enum HighlightThemeKind : byte
{
    /// <summary>使用深色高亮色板。</summary>
    Dark,
    /// <summary>使用浅色高亮色板。</summary>
    Light,
}

/// <summary>
/// 代码高亮器。语言检测和创建会话可能在后台执行，且可由多个代码块并发调用。
/// 同一个会话的更新和释放会串行执行。
/// </summary>
public interface ISyntaxHighlighter
{
    /// <summary>是否认识这个语言名（Markdown 围栏信息串的第一个词，如 "csharp"、"ts"、"py"）。</summary>
    bool SupportsLanguage(string? language);

    /// <summary>为一个代码块创建增量着色会话。</summary>
    IHighlightSession CreateSession(string language, HighlightThemeKind theme);

    /// <summary>主题的默认前景色和背景色（0xAARRGGBB），用于代码块底色与未着色文本。</summary>
    (uint Foreground, uint Background) GetThemeColors(HighlightThemeKind theme);
}

/// <summary>
/// 一个代码块的着色会话。流式中代码只在末尾增长：会话应缓存每个完整行结束时的语法状态，
/// 只为新增的完整行和最后一个未完成的行重新着色。
/// </summary>
public interface IHighlightSession : IDisposable
{
    /// <summary>
    /// 用完整的代码文本更新，返回每一行（支持 LF、CRLF 与 CR）的着色片段。
    /// 若新文本不是旧文本的追加（例如被替换），会话应从变化处重新着色。
    /// </summary>
    /// <remarks>同一行的片段按起始位置排序，使用非重叠的 UTF-16 范围。</remarks>
    IReadOnlyList<ImmutableArray<HighlightToken>> Update(string code);
}


/// <summary>Appended source can change tokens on the previous last line and newly appended lines.
/// Earlier complete lines retain their original tokenization.</summary>
internal interface IAppendStableSyntaxHighlighter : ISyntaxHighlighter;
