using System;
using System.Collections.Generic;
using System.Linq;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    // Autocompletion popup and call-tip support.
    public partial class ScintillaEditor
    {
        private const char CompletionSeparator = '\u0001'; // never appears in identifiers

        /// <summary>Words offered by <see cref="ShowCompletion()"/> when no explicit list is passed.</summary>
        public List<string> AutoCompleteWords { get; private set; } = new List<string>();

        /// <summary>
        /// Shows the completion popup for the word fragment left of the caret,
        /// filtered from <see cref="AutoCompleteWords"/>.
        /// </summary>
        public void ShowCompletion()
        {
            string fragment = GetWordFragmentBeforeCaret();
            var candidates = AutoCompleteWords
                .Where(w => fragment.Length == 0 ||
                            w.StartsWith(fragment, StringComparison.OrdinalIgnoreCase))
                .OrderBy(w => w, StringComparer.OrdinalIgnoreCase)
                .ToList();

            ShowCompletion(candidates, fragment.Length);
        }

        /// <summary>
        /// Shows the completion popup with the given items.
        /// </summary>
        /// <param name="items">Items to display (already filtered/sorted as desired).</param>
        /// <param name="lengthEntered">
        /// Number of characters already typed that the completion should replace.
        /// </param>
        public void ShowCompletion(IEnumerable<string> items, int lengthEntered)
        {
            if (items == null) throw new ArgumentNullException("items");
            var list = items.Where(s => !string.IsNullOrEmpty(s)).ToList();
            if (list.Count == 0)
            {
                CancelCompletion();
                return;
            }

            Send(SciMsg.SCI_AUTOCSETSEPARATOR, CompletionSeparator);
            Send(SciMsg.SCI_AUTOCSETIGNORECASE, 1);
            Send(SciMsg.SCI_AUTOCSETAUTOHIDE, 1);
            Send(SciMsg.SCI_AUTOCSETCANCELATSTART, 1);
            Send(SciMsg.SCI_AUTOCSETCHOOSESINGLE, 0);
            Send(SciMsg.SCI_AUTOCSETMAXHEIGHT, 10);
            Send(SciMsg.SCI_AUTOCSETORDER, SciMsg.SC_ORDER_PRESORTED);
            SendString(SciMsg.SCI_AUTOCSETFILLUPS, 0, "(.");

            string joined = string.Join(CompletionSeparator.ToString(), list);
            SendString(SciMsg.SCI_AUTOCSHOW, lengthEntered, joined);
        }

        /// <summary>Hides the completion popup if visible.</summary>
        public void CancelCompletion() { Send(SciMsg.SCI_AUTOCCANCEL); }

        /// <summary>True while the completion popup is visible.</summary>
        public bool IsCompletionActive { get { return Send(SciMsg.SCI_AUTOCACTIVE) != 0; } }

        /// <summary>Accepts the currently highlighted completion item.</summary>
        public void AcceptCompletion() { Send(SciMsg.SCI_AUTOCCOMPLETE); }

        /// <summary>Returns the identifier fragment immediately left of the caret.</summary>
        public string GetWordFragmentBeforeCaret()
        {
            int caret = CaretPosition;
            int start = Send(SciMsg.SCI_WORDSTARTPOSITION, caret, 1);
            if (start >= caret) return string.Empty;
            return GetTextRange(start, caret - start);
        }

        // --- Call tips -------------------------------------------------------

        /// <summary>
        /// Shows a call tip (function signature popup) at the given position.
        /// Use "\n" for multi-line tips.
        /// </summary>
        public void ShowCallTip(int position, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            SendString(SciMsg.SCI_CALLTIPSHOW, position, text);
        }

        /// <summary>Shows a call tip at the caret.</summary>
        public void ShowCallTip(string text) { ShowCallTip(CaretPosition, text); }

        /// <summary>Highlights a character range inside the visible call tip.</summary>
        public void SetCallTipHighlight(int start, int end)
        {
            Send(SciMsg.SCI_CALLTIPSETHLT, start, end);
        }

        /// <summary>Hides the call tip if visible.</summary>
        public void CancelCallTip() { Send(SciMsg.SCI_CALLTIPCANCEL); }

        /// <summary>True while a call tip is visible.</summary>
        public bool IsCallTipActive { get { return Send(SciMsg.SCI_CALLTIPACTIVE) != 0; } }
    }
}
