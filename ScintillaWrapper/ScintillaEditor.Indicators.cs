using System;
using System.Drawing;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    // Indicator support: error/warning squiggles, search-result highlighting
    // and arbitrary custom highlight ranges.
    public partial class ScintillaEditor
    {
        private void InitializeIndicators()
        {
            DefineIndicator((int)IndicatorKind.ErrorSquiggle, IndicatorStyle.Squiggle,
                            Color.FromArgb(224, 32, 32), 255, drawUnder: true);
            DefineIndicator((int)IndicatorKind.WarningSquiggle, IndicatorStyle.Squiggle,
                            Color.FromArgb(0, 128, 0), 255, drawUnder: true);
            DefineIndicator((int)IndicatorKind.SearchHighlight, IndicatorStyle.StraightBox,
                            Color.FromArgb(255, 165, 0), 90, drawUnder: true);
            DefineIndicator((int)IndicatorKind.CustomHighlight, IndicatorStyle.RoundBox,
                            Color.FromArgb(0, 160, 255), 70, drawUnder: true);
        }

        /// <summary>
        /// Configures the appearance of an indicator number (use 8–31 for
        /// application indicators; 0–7 are reserved by lexers).
        /// </summary>
        /// <param name="indicatorNumber">Indicator slot to configure.</param>
        /// <param name="style">Visual style.</param>
        /// <param name="color">Indicator colour.</param>
        /// <param name="alpha">Fill translucency 0–255 (box styles only).</param>
        /// <param name="drawUnder">Draw beneath the text rather than over it.</param>
        public void DefineIndicator(int indicatorNumber, IndicatorStyle style,
                                    Color color, int alpha = 255, bool drawUnder = true)
        {
            if (indicatorNumber < 0 || indicatorNumber > 31)
                throw new ArgumentOutOfRangeException("indicatorNumber");

            Send(SciMsg.SCI_INDICSETSTYLE, indicatorNumber, (int)style);
            Send(SciMsg.SCI_INDICSETFORE, indicatorNumber, ColorToBgr(color));
            Send(SciMsg.SCI_INDICSETALPHA, indicatorNumber, Math.Max(0, Math.Min(255, alpha)));
            Send(SciMsg.SCI_INDICSETOUTLINEALPHA, indicatorNumber,
                 Math.Max(0, Math.Min(255, alpha + 60)));
            Send(SciMsg.SCI_INDICSETUNDER, indicatorNumber, drawUnder ? 1 : 0);
        }

        /// <summary>Fills a document range with the given indicator.</summary>
        public void FillIndicator(IndicatorKind kind, int position, int length)
        {
            FillIndicator((int)kind, position, length);
        }

        /// <summary>Fills a document range with the given indicator number.</summary>
        public void FillIndicator(int indicatorNumber, int position, int length)
        {
            Send(SciMsg.SCI_SETINDICATORCURRENT, indicatorNumber);
            Send(SciMsg.SCI_INDICATORFILLRANGE, position, length);
        }

        /// <summary>Removes an indicator from a document range.</summary>
        public void ClearIndicator(IndicatorKind kind, int position, int length)
        {
            ClearIndicator((int)kind, position, length);
        }

        /// <summary>Removes an indicator number from a document range.</summary>
        public void ClearIndicator(int indicatorNumber, int position, int length)
        {
            Send(SciMsg.SCI_SETINDICATORCURRENT, indicatorNumber);
            Send(SciMsg.SCI_INDICATORCLEARRANGE, position, length);
        }

        /// <summary>Removes an indicator from the whole document.</summary>
        public void ClearIndicatorAll(IndicatorKind kind)
        {
            ClearIndicator((int)kind, 0, TextLength);
        }

        /// <summary>True when the indicator is present at the given position.</summary>
        public bool HasIndicatorAt(IndicatorKind kind, int position)
        {
            return Send(SciMsg.SCI_INDICATORVALUEAT, (int)kind, position) != 0;
        }

        /// <summary>
        /// Highlights every occurrence of <paramref name="text"/> with the
        /// search-highlight indicator and returns the number of matches.
        /// </summary>
        public int HighlightAllOccurrences(string text, SearchFlags flags = SearchFlags.None)
        {
            ClearIndicatorAll(IndicatorKind.SearchHighlight);
            if (string.IsNullOrEmpty(text)) return 0;

            int count = 0;
            foreach (var match in FindAll(text, flags))
            {
                FillIndicator(IndicatorKind.SearchHighlight, match.Position, match.Length);
                count++;
                if (count >= 5000) break; // safety valve on massive documents
            }
            return count;
        }
    }
}
