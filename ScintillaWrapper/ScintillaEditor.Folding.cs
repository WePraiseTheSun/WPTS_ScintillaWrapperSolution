using System;
using System.Drawing;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    // Code folding: fold margin setup, expand/collapse operations.
    public partial class ScintillaEditor
    {
        private bool _foldingEnabled;

        /// <summary>Enables or disables the code-folding margin.</summary>
        public bool FoldingEnabled
        {
            get { return _foldingEnabled; }
            set
            {
                _foldingEnabled = value;
                if (value) EnableFoldMargin(); else DisableFoldMargin();
            }
        }

        private void EnableFoldMargin()
        {
            // Ask the lexer to compute fold structure.
            SetLexerProperty("fold", "1");
            SetLexerProperty("fold.compact", "0");
            SetLexerProperty("fold.comment", "1");
            SetLexerProperty("fold.preprocessor", "1");
            SetLexerProperty("fold.html", "1");

            Send(SciMsg.SCI_SETMARGINTYPEN, FoldMarginIndex, SciMsg.SC_MARGIN_SYMBOL);
            Send(SciMsg.SCI_SETMARGINMASKN, new IntPtr(FoldMarginIndex),
                 new IntPtr(unchecked((int)SciMsg.SC_MASK_FOLDERS)));
            Send(SciMsg.SCI_SETMARGINWIDTHN, FoldMarginIndex, 16);
            Send(SciMsg.SCI_SETMARGINSENSITIVEN, FoldMarginIndex, 1);

            // VS-style box +/- glyphs with connecting lines.
            SetFoldMarker(SciMsg.SC_MARKNUM_FOLDER, SciMsg.SC_MARK_BOXPLUS);
            SetFoldMarker(SciMsg.SC_MARKNUM_FOLDEROPEN, SciMsg.SC_MARK_BOXMINUS);
            SetFoldMarker(SciMsg.SC_MARKNUM_FOLDEREND, SciMsg.SC_MARK_BOXPLUSCONNECTED);
            SetFoldMarker(SciMsg.SC_MARKNUM_FOLDEROPENMID, SciMsg.SC_MARK_BOXMINUSCONNECTED);
            SetFoldMarker(SciMsg.SC_MARKNUM_FOLDERMIDTAIL, SciMsg.SC_MARK_TCORNER);
            SetFoldMarker(SciMsg.SC_MARKNUM_FOLDERTAIL, SciMsg.SC_MARK_LCORNER);
            SetFoldMarker(SciMsg.SC_MARKNUM_FOLDERSUB, SciMsg.SC_MARK_VLINE);

            // Draw a horizontal line after a contracted fold.
            Send(SciMsg.SCI_SETFOLDFLAGS, SciMsg.SC_FOLDFLAG_LINEAFTER_CONTRACTED);

            // Let Scintilla auto-show hidden lines when they are edited.
            Send(SciMsg.SCI_SETAUTOMATICFOLD,
                 SciMsg.SC_AUTOMATICFOLD_SHOW | SciMsg.SC_AUTOMATICFOLD_CHANGE);

            ApplyFoldMarkerColors(_currentTheme ?? EditorTheme.Light);
            Restyle();
        }

        private void DisableFoldMargin()
        {
            Send(SciMsg.SCI_SETMARGINWIDTHN, FoldMarginIndex, 0);
            SetLexerProperty("fold", "0");
        }

        private void SetFoldMarker(int markerNumber, int symbol)
        {
            Send(SciMsg.SCI_MARKERDEFINE, markerNumber, symbol);
        }

        private void ApplyFoldMarkerColors(EditorTheme theme)
        {
            int fore = ColorToBgr(theme.FoldMarkerFore);
            int back = ColorToBgr(theme.FoldMarkerBack);
            for (int m = SciMsg.SC_MARKNUM_FOLDEREND; m <= SciMsg.SC_MARKNUM_FOLDEROPEN; m++)
            {
                // Note: for fold markers Scintilla swaps the meaning —
                // SETFORE paints the "pen" and SETBACK the glyph body.
                Send(SciMsg.SCI_MARKERSETFORE, m, back);
                Send(SciMsg.SCI_MARKERSETBACK, m, fore);
            }
            Send(SciMsg.SCI_SETFOLDMARGINCOLOUR, 1, ColorToBgr(theme.FoldMarginBack));
            Send(SciMsg.SCI_SETFOLDMARGINHICOLOUR, 1, ColorToBgr(theme.FoldMarginBack));
        }

        /// <summary>Toggles the fold at the given header line.</summary>
        public void ToggleFold(int line) { Send(SciMsg.SCI_TOGGLEFOLD, line); }

        /// <summary>Collapses every fold point in the document.</summary>
        public void FoldAll() { Send(SciMsg.SCI_FOLDALL, SciMsg.SC_FOLDACTION_CONTRACT); }

        /// <summary>Expands every fold point in the document.</summary>
        public void ExpandAll() { Send(SciMsg.SCI_FOLDALL, SciMsg.SC_FOLDACTION_EXPAND); }

        /// <summary>Collapses the fold containing the caret (walking up to the nearest header).</summary>
        public void FoldCurrent()
        {
            int line = CurrentLine;
            int level = Send(SciMsg.SCI_GETFOLDLEVEL, line);
            if ((level & SciMsg.SC_FOLDLEVELHEADERFLAG) == 0)
                line = Send(SciMsg.SCI_GETFOLDPARENT, line);
            if (line >= 0)
            {
                Send(SciMsg.SCI_SETFOLDEXPANDED, line, 0);
                int lastChild = Send(SciMsg.SCI_GETLASTCHILD, line, -1);
                if (lastChild > line)
                    Send(SciMsg.SCI_HIDELINES, line + 1, lastChild);
            }
        }

        /// <summary>Expands the fold at the caret including nested children.</summary>
        public void ExpandCurrent()
        {
            int line = CurrentLine;
            Send(SciMsg.SCI_EXPANDCHILDREN, line, Send(SciMsg.SCI_GETFOLDLEVEL, line));
            Send(SciMsg.SCI_ENSUREVISIBLE, line);
        }

        /// <summary>True when the given line is a fold header.</summary>
        public bool IsFoldHeader(int line)
        {
            return (Send(SciMsg.SCI_GETFOLDLEVEL, line) & SciMsg.SC_FOLDLEVELHEADERFLAG) != 0;
        }

        /// <summary>True when the fold at the header line is expanded.</summary>
        public bool IsFoldExpanded(int line)
        {
            return Send(SciMsg.SCI_GETFOLDEXPANDED, line) != 0;
        }

        /// <summary>Forces the lexer to re-style (and re-fold) the whole document.</summary>
        public void Restyle()
        {
            Send(SciMsg.SCI_COLOURISE, 0, -1);
        }
    }
}
