using System;
using System.ComponentModel;
using System.Drawing;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    // View configuration: margins, line numbers, word wrap, whitespace,
    // zoom, tabs/indentation, fonts.
    public partial class ScintillaEditor
    {
        /// <summary>Margin index used for line numbers.</summary>
        public const int LineNumberMarginIndex = 0;
        /// <summary>Margin index used for symbol markers (bookmarks, breakpoints, ...).</summary>
        public const int SymbolMarginIndex = 1;
        /// <summary>Margin index used for code folding.</summary>
        public const int FoldMarginIndex = 2;

        private bool _showLineNumbers = true;
        private int _lineNumberMinWidth = 40;
        private string _fontName = "Consolas";
        private int _fontSizePoints = 11;

        /// <summary>Shows or hides the line-number margin.</summary>
        [DefaultValue(true)]
        [Description("Shows the line number margin.")]
        public bool ShowLineNumbers
        {
            get { return _showLineNumbers; }
            set
            {
                _showLineNumbers = value;
                UpdateLineNumberMargin();
            }
        }

        /// <summary>Minimum pixel width of the line-number margin.</summary>
        [DefaultValue(40)]
        public int LineNumberMinWidth
        {
            get { return _lineNumberMinWidth; }
            set { _lineNumberMinWidth = Math.Max(0, value); UpdateLineNumberMargin(); }
        }

        /// <summary>
        /// Recomputes the line-number margin width to fit the current line
        /// count. Call after loading large documents (also invoked
        /// automatically when text is set through <see cref="Text"/>).
        /// </summary>
        public void UpdateLineNumberMargin()
        {
            if (!IsHandleCreated) return;
            if (!_showLineNumbers)
            {
                Send(SciMsg.SCI_SETMARGINWIDTHN, LineNumberMarginIndex, 0);
                return;
            }

            int digits = Math.Max(3, LineCount.ToString().Length + 1);
            string probe = new string('9', digits);
            int width = SendString(SciMsg.SCI_TEXTWIDTH, SciMsg.STYLE_LINENUMBER, probe);
            Send(SciMsg.SCI_SETMARGINTYPEN, LineNumberMarginIndex, SciMsg.SC_MARGIN_NUMBER);
            Send(SciMsg.SCI_SETMARGINWIDTHN, LineNumberMarginIndex, Math.Max(width, _lineNumberMinWidth));
        }

        /// <summary>Gets or sets word-wrap mode.</summary>
        [DefaultValue(WrapMode.None)]
        [Description("Word wrapping mode.")]
        public WrapMode WrapMode
        {
            get { return (WrapMode)Send(SciMsg.SCI_GETWRAPMODE); }
            set { Send(SciMsg.SCI_SETWRAPMODE, (int)value); }
        }

        /// <summary>Gets or sets whitespace visibility.</summary>
        [DefaultValue(WhitespaceMode.Invisible)]
        [Description("Whether spaces and tabs are drawn as visible glyphs.")]
        public WhitespaceMode WhitespaceVisibility
        {
            get { return (WhitespaceMode)Send(SciMsg.SCI_GETVIEWWS); }
            set { Send(SciMsg.SCI_SETVIEWWS, (int)value); }
        }

        /// <summary>Shows indentation guides.</summary>
        [DefaultValue(false)]
        public bool ShowIndentationGuides
        {
            get { return Send(SciMsg.SCI_GETINDENTATIONGUIDES) != SciMsg.SC_IV_NONE; }
            set { Send(SciMsg.SCI_SETINDENTATIONGUIDES, value ? SciMsg.SC_IV_LOOKBOTH : SciMsg.SC_IV_NONE); }
        }

        /// <summary>Gets or sets the tab width in characters.</summary>
        [DefaultValue(4)]
        public int TabWidth
        {
            get { return Send(SciMsg.SCI_GETTABWIDTH); }
            set
            {
                Send(SciMsg.SCI_SETTABWIDTH, Math.Max(1, value));
                Send(SciMsg.SCI_SETINDENT, Math.Max(1, value));
            }
        }

        /// <summary>When true, pressing Tab inserts a tab character; otherwise spaces.</summary>
        [DefaultValue(false)]
        public bool UseTabs
        {
            get { return Send(SciMsg.SCI_GETUSETABS) != 0; }
            set { Send(SciMsg.SCI_SETUSETABS, value ? 1 : 0); }
        }

        /// <summary>Gets or sets zoom in points relative to the base size (-10 .. +20).</summary>
        [Browsable(false)]
        public int Zoom
        {
            get { return Send(SciMsg.SCI_GETZOOM); }
            set { Send(SciMsg.SCI_SETZOOM, value); }
        }

        public void ZoomIn() { Send(SciMsg.SCI_ZOOMIN); }
        public void ZoomOut() { Send(SciMsg.SCI_ZOOMOUT); }
        public void ZoomReset() { Send(SciMsg.SCI_SETZOOM, 0); }

        /// <summary>Highlights the line containing the caret.</summary>
        [DefaultValue(true)]
        public bool HighlightCurrentLine
        {
            get { return _highlightCurrentLine; }
            set
            {
                _highlightCurrentLine = value;
                Send(SciMsg.SCI_SETCARETLINEVISIBLE, value ? 1 : 0);
            }
        }
        private bool _highlightCurrentLine = true;

        /// <summary>
        /// Sets the editor font for all styles. Prefer calling this over the
        /// inherited <see cref="Control.Font"/> so that every lexer style is
        /// updated consistently.
        /// </summary>
        public void SetEditorFont(string fontName, int sizePoints)
        {
            if (string.IsNullOrEmpty(fontName)) throw new ArgumentNullException("fontName");
            if (sizePoints < 4 || sizePoints > 96)
                throw new ArgumentOutOfRangeException("sizePoints", "Font size must be 4–96 pt.");

            _fontName = fontName;
            _fontSizePoints = sizePoints;

            SendString(SciMsg.SCI_STYLESETFONT, SciMsg.STYLE_DEFAULT, fontName);
            Send(SciMsg.SCI_STYLESETSIZE, SciMsg.STYLE_DEFAULT, sizePoints);

            // Re-apply the current theme + language so STYLECLEARALL
            // propagates the new font to every style.
            ReapplyStyling();
            UpdateLineNumberMargin();
        }

        /// <summary>Currently configured editor font name.</summary>
        [Browsable(false)]
        public string EditorFontName { get { return _fontName; } }

        /// <summary>Currently configured editor font size in points.</summary>
        [Browsable(false)]
        public int EditorFontSize { get { return _fontSizePoints; } }
    }
}
