using System;
using System.Collections.Generic;
using System.Text;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    /// <summary>Describes a single search match.</summary>
    public struct SearchMatch
    {
        public SearchMatch(int position, int length)
        {
            Position = position;
            Length = length;
        }

        /// <summary>Byte offset of the match.</summary>
        public readonly int Position;
        /// <summary>Byte length of the match.</summary>
        public readonly int Length;
        public int End { get { return Position + Length; } }
    }

    // Find / replace built on Scintilla's high-performance target API.
    public partial class ScintillaEditor
    {
        /// <summary>
        /// Finds the next occurrence of <paramref name="text"/> starting at
        /// <paramref name="startPosition"/>. Returns null when not found.
        /// </summary>
        public SearchMatch? Find(string text, int startPosition, SearchFlags flags = SearchFlags.None,
                                 bool wrapAround = true)
        {
            if (string.IsNullOrEmpty(text)) return null;

            var match = FindInRange(text, startPosition, TextLength, flags);
            if (match == null && wrapAround && startPosition > 0)
                match = FindInRange(text, 0, startPosition, flags);
            return match;
        }

        /// <summary>
        /// Finds the previous occurrence of <paramref name="text"/> ending
        /// before <paramref name="startPosition"/>. Returns null when not found.
        /// </summary>
        public SearchMatch? FindPrevious(string text, int startPosition,
                                         SearchFlags flags = SearchFlags.None,
                                         bool wrapAround = true)
        {
            if (string.IsNullOrEmpty(text)) return null;

            // Searching backwards: target start > target end.
            var match = FindInRange(text, startPosition, 0, flags);
            if (match == null && wrapAround)
                match = FindInRange(text, TextLength, startPosition, flags);
            return match;
        }

        private SearchMatch? FindInRange(string text, int start, int end, SearchFlags flags)
        {
            Send(SciMsg.SCI_SETSEARCHFLAGS, (int)flags);
            Send(SciMsg.SCI_SETTARGETSTART, start);
            Send(SciMsg.SCI_SETTARGETEND, end);

            byte[] bytes = Encoding.UTF8.GetBytes(text);
            int pos;
            unsafe
            {
                fixed (byte* p = bytes)
                    pos = (int)Send(SciMsg.SCI_SEARCHINTARGET, new IntPtr(bytes.Length), new IntPtr(p));
            }

            if (pos < 0) return null;
            int matchEnd = Send(SciMsg.SCI_GETTARGETEND);
            return new SearchMatch(pos, matchEnd - pos);
        }

        /// <summary>
        /// Finds and selects the next occurrence after the current selection.
        /// Returns true when a match was found and selected.
        /// </summary>
        public bool FindNextAndSelect(string text, SearchFlags flags = SearchFlags.None,
                                      bool wrapAround = true)
        {
            var match = Find(text, SelectionEnd, flags, wrapAround);
            if (match == null) return false;
            SetSelection(match.Value.Position, match.Value.End);
            Send(SciMsg.SCI_SCROLLCARET);
            return true;
        }

        /// <summary>
        /// Finds and selects the previous occurrence before the current
        /// selection. Returns true when a match was found and selected.
        /// </summary>
        public bool FindPreviousAndSelect(string text, SearchFlags flags = SearchFlags.None,
                                          bool wrapAround = true)
        {
            var match = FindPrevious(text, SelectionStart, flags, wrapAround);
            if (match == null) return false;
            SetSelection(match.Value.Position, match.Value.End);
            Send(SciMsg.SCI_SCROLLCARET);
            return true;
        }

        /// <summary>Enumerates every match of <paramref name="text"/> in the document.</summary>
        public IEnumerable<SearchMatch> FindAll(string text, SearchFlags flags = SearchFlags.None)
        {
            if (string.IsNullOrEmpty(text)) yield break;

            int pos = 0;
            int docEnd = TextLength;
            while (pos <= docEnd)
            {
                var match = FindInRange(text, pos, docEnd, flags);
                if (match == null) yield break;
                yield return match.Value;
                // Guard against zero-length regex matches looping forever.
                pos = match.Value.Length > 0 ? match.Value.End : match.Value.Position + 1;
            }
        }

        /// <summary>
        /// Replaces the current selection when it matches the search text,
        /// then finds and selects the next occurrence.
        /// Returns true when a replacement occurred.
        /// </summary>
        public bool ReplaceNext(string searchText, string replacement,
                                SearchFlags flags = SearchFlags.None)
        {
            if (string.IsNullOrEmpty(searchText)) return false;
            replacement = replacement ?? string.Empty;

            bool replaced = false;

            // Does the current selection match?
            var selMatch = FindInRange(searchText, SelectionStart, SelectionEnd, flags);
            if (selMatch != null &&
                selMatch.Value.Position == SelectionStart &&
                selMatch.Value.End == SelectionEnd)
            {
                Send(SciMsg.SCI_SETTARGETSTART, SelectionStart);
                Send(SciMsg.SCI_SETTARGETEND, SelectionEnd);
                ReplaceTargetInternal(replacement, (flags & SearchFlags.Regex) != 0);
                replaced = true;
            }

            FindNextAndSelect(searchText, flags);
            return replaced;
        }

        /// <summary>
        /// Replaces every occurrence in the document as a single undo step.
        /// Returns the number of replacements made.
        /// </summary>
        public int ReplaceAll(string searchText, string replacement,
                              SearchFlags flags = SearchFlags.None)
        {
            if (string.IsNullOrEmpty(searchText)) return 0;
            replacement = replacement ?? string.Empty;
            bool regex = (flags & SearchFlags.Regex) != 0;

            int count = 0;
            using (BeginUndoAction())
            {
                int pos = 0;
                while (true)
                {
                    var match = FindInRange(searchText, pos, TextLength, flags);
                    if (match == null) break;

                    Send(SciMsg.SCI_SETTARGETSTART, match.Value.Position);
                    Send(SciMsg.SCI_SETTARGETEND, match.Value.End);
                    int newLen = ReplaceTargetInternal(replacement, regex);

                    count++;
                    pos = match.Value.Position + Math.Max(newLen, 1);
                    if (count >= 1000000) break; // hard safety limit
                }
            }
            return count;
        }

        private int ReplaceTargetInternal(string replacement, bool regex)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(replacement);
            unsafe
            {
                fixed (byte* p = bytes)
                {
                    return (int)Send(regex ? SciMsg.SCI_REPLACETARGETRE : SciMsg.SCI_REPLACETARGET,
                                     new IntPtr(bytes.Length), new IntPtr(p));
                }
            }
        }
    }
}
