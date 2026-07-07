using System;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    /// <summary>Languages with built-in lexer configuration.</summary>
    public enum Language
    {
        /// <summary>Plain text — no lexer.</summary>
        None,
        CSharp,
        Cpp,
        Xml,
        Json,
        Sql,
        Html,
        Python
    }

    /// <summary>Well-known marker slots reserved by the wrapper (0–24 available; 25–31 used for folding).</summary>
    public enum MarkerKind
    {
        Bookmark = 0,
        Breakpoint = 1,
        Error = 2,
        Warning = 3
    }

    /// <summary>Well-known indicator slots reserved by the wrapper (8+ are free for containers).</summary>
    public enum IndicatorKind
    {
        ErrorSquiggle = 8,
        WarningSquiggle = 9,
        SearchHighlight = 10,
        CustomHighlight = 11
    }

    /// <summary>Visual style of an indicator.</summary>
    public enum IndicatorStyle
    {
        Plain = SciMsg.INDIC_PLAIN,
        Squiggle = SciMsg.INDIC_SQUIGGLE,
        TT = SciMsg.INDIC_TT,
        Diagonal = SciMsg.INDIC_DIAGONAL,
        Strike = SciMsg.INDIC_STRIKE,
        Hidden = SciMsg.INDIC_HIDDEN,
        Box = SciMsg.INDIC_BOX,
        RoundBox = SciMsg.INDIC_ROUNDBOX,
        StraightBox = SciMsg.INDIC_STRAIGHTBOX,
        Dash = SciMsg.INDIC_DASH,
        Dots = SciMsg.INDIC_DOTS,
        SquiggleLow = SciMsg.INDIC_SQUIGGLELOW,
        DotBox = SciMsg.INDIC_DOTBOX,
        FullBox = SciMsg.INDIC_FULLBOX,
        TextFore = SciMsg.INDIC_TEXTFORE
    }

    /// <summary>Marker glyph shape.</summary>
    public enum MarkerSymbol
    {
        Circle = SciMsg.SC_MARK_CIRCLE,
        RoundRect = SciMsg.SC_MARK_ROUNDRECT,
        Arrow = SciMsg.SC_MARK_ARROW,
        SmallRect = SciMsg.SC_MARK_SMALLRECT,
        ShortArrow = SciMsg.SC_MARK_SHORTARROW,
        Empty = SciMsg.SC_MARK_EMPTY,
        ArrowDown = SciMsg.SC_MARK_ARROWDOWN,
        Minus = SciMsg.SC_MARK_MINUS,
        Plus = SciMsg.SC_MARK_PLUS,
        Background = SciMsg.SC_MARK_BACKGROUND,
        DotDotDot = SciMsg.SC_MARK_DOTDOTDOT,
        Arrows = SciMsg.SC_MARK_ARROWS,
        FullRect = SciMsg.SC_MARK_FULLRECT,
        LeftRect = SciMsg.SC_MARK_LEFTRECT,
        Bookmark = SciMsg.SC_MARK_BOOKMARK
    }

    /// <summary>Word wrap mode.</summary>
    public enum WrapMode
    {
        None = SciMsg.SC_WRAP_NONE,
        Word = SciMsg.SC_WRAP_WORD,
        Char = SciMsg.SC_WRAP_CHAR,
        Whitespace = SciMsg.SC_WRAP_WHITESPACE
    }

    /// <summary>Whitespace visibility mode.</summary>
    public enum WhitespaceMode
    {
        Invisible = SciMsg.SCWS_INVISIBLE,
        VisibleAlways = SciMsg.SCWS_VISIBLEALWAYS,
        VisibleAfterIndent = SciMsg.SCWS_VISIBLEAFTERINDENT,
        VisibleOnlyInIndent = SciMsg.SCWS_VISIBLEONLYININDENT
    }

    /// <summary>Line-ending mode of the document.</summary>
    public enum EolMode
    {
        CrLf = SciMsg.SC_EOL_CRLF,
        Cr = SciMsg.SC_EOL_CR,
        Lf = SciMsg.SC_EOL_LF
    }

    /// <summary>Search options for Find/Replace operations.</summary>
    [Flags]
    public enum SearchFlags
    {
        None = SciMsg.SCFIND_NONE,
        WholeWord = SciMsg.SCFIND_WHOLEWORD,
        MatchCase = SciMsg.SCFIND_MATCHCASE,
        WordStart = SciMsg.SCFIND_WORDSTART,
        /// <summary>Scintilla basic regular expressions.</summary>
        Regex = SciMsg.SCFIND_REGEXP,
        /// <summary>Interpret () and \ POSIX-style (use together with Regex).</summary>
        Posix = SciMsg.SCFIND_POSIX,
        /// <summary>Use the C++11 &lt;regex&gt; engine (use together with Regex).</summary>
        Cxx11Regex = SciMsg.SCFIND_CXX11REGEX
    }
}
