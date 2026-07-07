using System;
using System.Collections.Generic;
using System.Drawing;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    // Marker support: bookmarks, breakpoints, error and warning markers in
    // the symbol margin, plus a public API for custom markers.
    public partial class ScintillaEditor
    {
        private void InitializeMarkers()
        {
            // Symbol margin (index 1) receives clicks and shows the four
            // well-known marker kinds.
            Send(SciMsg.SCI_SETMARGINTYPEN, SymbolMarginIndex, SciMsg.SC_MARGIN_SYMBOL);
            Send(SciMsg.SCI_SETMARGINWIDTHN, SymbolMarginIndex, 18);
            Send(SciMsg.SCI_SETMARGINSENSITIVEN, SymbolMarginIndex, 1);

            // Mask: everything except the fold markers.
            Send(SciMsg.SCI_SETMARGINMASKN, new IntPtr(SymbolMarginIndex),
                 new IntPtr(unchecked((int)~SciMsg.SC_MASK_FOLDERS)));

            DefineMarker((int)MarkerKind.Bookmark, MarkerSymbol.Bookmark,
                         Color.FromArgb(0, 122, 204), Color.FromArgb(0, 122, 204));
            DefineMarker((int)MarkerKind.Breakpoint, MarkerSymbol.Circle,
                         Color.FromArgb(140, 0, 0), Color.FromArgb(197, 27, 27));
            DefineMarker((int)MarkerKind.Error, MarkerSymbol.ShortArrow,
                         Color.FromArgb(160, 0, 0), Color.FromArgb(230, 62, 62));
            DefineMarker((int)MarkerKind.Warning, MarkerSymbol.SmallRect,
                         Color.FromArgb(150, 110, 0), Color.FromArgb(255, 200, 60));
        }

        /// <summary>
        /// Defines the glyph and colours of a marker number (0–24;
        /// numbers 25–31 are reserved for fold markers).
        /// </summary>
        public void DefineMarker(int markerNumber, MarkerSymbol symbol, Color fore, Color back)
        {
            if (markerNumber < 0 || markerNumber > 24)
                throw new ArgumentOutOfRangeException("markerNumber", "Custom markers must use 0–24.");

            Send(SciMsg.SCI_MARKERDEFINE, markerNumber, (int)symbol);
            Send(SciMsg.SCI_MARKERSETFORE, markerNumber, ColorToBgr(fore));
            Send(SciMsg.SCI_MARKERSETBACK, markerNumber, ColorToBgr(back));
        }

        /// <summary>Adds a marker to a line. Returns a handle usable to track the marker.</summary>
        public int AddMarker(int line, MarkerKind kind) { return AddMarker(line, (int)kind); }

        /// <summary>Adds a marker (by raw number) to a line.</summary>
        public int AddMarker(int line, int markerNumber)
        {
            return Send(SciMsg.SCI_MARKERADD, line, markerNumber);
        }

        /// <summary>Removes a marker kind from a line.</summary>
        public void RemoveMarker(int line, MarkerKind kind)
        {
            Send(SciMsg.SCI_MARKERDELETE, line, (int)kind);
        }

        /// <summary>Removes all markers of the given kind from the document.</summary>
        public void ClearMarkers(MarkerKind kind)
        {
            Send(SciMsg.SCI_MARKERDELETEALL, (int)kind);
        }

        /// <summary>Removes every marker (all kinds) from the document.</summary>
        public void ClearAllMarkers()
        {
            Send(SciMsg.SCI_MARKERDELETEALL, -1);
        }

        /// <summary>True when the line carries the given marker kind.</summary>
        public bool HasMarker(int line, MarkerKind kind)
        {
            int mask = Send(SciMsg.SCI_MARKERGET, line);
            return (mask & (1 << (int)kind)) != 0;
        }

        /// <summary>Toggles a marker kind on a line and returns the new state.</summary>
        public bool ToggleMarker(int line, MarkerKind kind)
        {
            if (HasMarker(line, kind))
            {
                RemoveMarker(line, kind);
                return false;
            }
            AddMarker(line, kind);
            return true;
        }

        /// <summary>
        /// Finds the next line at or after <paramref name="startLine"/> that
        /// carries the marker kind; returns -1 when none is found.
        /// </summary>
        public int FindNextMarker(int startLine, MarkerKind kind)
        {
            return Send(SciMsg.SCI_MARKERNEXT, startLine, 1 << (int)kind);
        }

        /// <summary>
        /// Finds the previous line at or before <paramref name="startLine"/>
        /// that carries the marker kind; returns -1 when none is found.
        /// </summary>
        public int FindPreviousMarker(int startLine, MarkerKind kind)
        {
            return Send(SciMsg.SCI_MARKERPREVIOUS, startLine, 1 << (int)kind);
        }

        /// <summary>Enumerates every line carrying the given marker kind.</summary>
        public IEnumerable<int> GetMarkedLines(MarkerKind kind)
        {
            int line = FindNextMarker(0, kind);
            while (line >= 0)
            {
                yield return line;
                line = FindNextMarker(line + 1, kind);
            }
        }

        /// <summary>Converts a .NET colour to Scintilla's 0x00BBGGRR format.</summary>
        internal static int ColorToBgr(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }
    }
}
