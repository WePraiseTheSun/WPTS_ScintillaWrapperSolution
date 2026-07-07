using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    // Lexer/language selection and theme application. All lexer style
    // numbers below come from SciLexer.h and are stable.
    public partial class ScintillaEditor
    {
        private Language _language = Language.None;
        private EditorTheme _currentTheme;

        /// <summary>The theme currently applied to the editor.</summary>
        [Browsable(false)]
        public EditorTheme CurrentTheme { get { return _currentTheme; } }

        /// <summary>Gets or sets the syntax-highlighting language.</summary>
        [DefaultValue(Language.None)]
        [Description("Syntax highlighting language.")]
        public Language Language
        {
            get { return _language; }
            set
            {
                _language = value;
                if (IsHandleCreated)
                {
                    SelectLexer(value);
                    ReapplyStyling();
                }
            }
        }

        /// <summary>Sets a named lexer property (e.g. "fold" = "1").</summary>
        public void SetLexerProperty(string name, string value)
        {
            SendStringString(SciMsg.SCI_SETPROPERTY, name, value);
        }

        /// <summary>Sets a keyword list for the current lexer (list index 0–8).</summary>
        public void SetKeywords(int listIndex, string spaceSeparatedKeywords)
        {
            SendString(SciMsg.SCI_SETKEYWORDS, listIndex, spaceSeparatedKeywords ?? string.Empty);
        }

        /// <summary>Applies a colour theme to the editor and current language.</summary>
        public void ApplyTheme(EditorTheme theme)
        {
            if (theme == null) throw new ArgumentNullException("theme");
            _currentTheme = theme;
            ReapplyStyling();
        }

        /// <summary>Re-applies theme + language styles (e.g. after a font change).</summary>
        private void ReapplyStyling()
        {
            var theme = _currentTheme ?? EditorTheme.Light;

            // 1. Base style, then propagate to all 256 styles.
            SendString(SciMsg.SCI_STYLESETFONT, SciMsg.STYLE_DEFAULT, _fontName);
            Send(SciMsg.SCI_STYLESETSIZE, SciMsg.STYLE_DEFAULT, _fontSizePoints);
            SetStyleColors(SciMsg.STYLE_DEFAULT, theme.DefaultFore, theme.DefaultBack);
            Send(SciMsg.SCI_STYLECLEARALL);

            // 2. Fixed UI styles.
            SetStyleColors(SciMsg.STYLE_LINENUMBER, theme.LineNumberFore, theme.LineNumberBack);
            SetStyleColors(SciMsg.STYLE_INDENTGUIDE, theme.IndentGuide, theme.DefaultBack);
            SetStyleColors(SciMsg.STYLE_BRACELIGHT, theme.BraceMatchFore, theme.DefaultBack);
            Send(SciMsg.SCI_STYLESETBOLD, SciMsg.STYLE_BRACELIGHT, 1);
            SetStyleColors(SciMsg.STYLE_BRACEBAD, theme.BraceBadFore, theme.DefaultBack);
            Send(SciMsg.SCI_STYLESETBOLD, SciMsg.STYLE_BRACEBAD, 1);

            Send(SciMsg.SCI_SETCARETFORE, ColorToBgr(theme.CaretColor));
            Send(SciMsg.SCI_SETCARETLINEBACK, ColorToBgr(theme.CaretLineBack));
            Send(SciMsg.SCI_SETCARETLINEVISIBLE, _highlightCurrentLine ? 1 : 0);
            Send(SciMsg.SCI_SETSELBACK, 1, ColorToBgr(theme.SelectionBack));
            Send(SciMsg.SCI_SETWHITESPACEFORE, 1, ColorToBgr(theme.WhitespaceFore));
            Send(SciMsg.SCI_CALLTIPSETBACK, ColorToBgr(theme.CallTipBack));
            Send(SciMsg.SCI_CALLTIPSETFORE, ColorToBgr(theme.CallTipFore));

            if (_foldingEnabled)
                ApplyFoldMarkerColors(theme);

            // 3. Language styles.
            ApplyLanguageStyles(theme);
            Restyle();
        }

        private void SetStyleColors(int style, Color fore, Color back)
        {
            Send(SciMsg.SCI_STYLESETFORE, style, ColorToBgr(fore));
            Send(SciMsg.SCI_STYLESETBACK, style, ColorToBgr(back));
        }

        private void SetStyle(int style, Color fore, bool bold = false, bool italic = false)
        {
            Send(SciMsg.SCI_STYLESETFORE, style, ColorToBgr(fore));
            if (bold) Send(SciMsg.SCI_STYLESETBOLD, style, 1);
            if (italic) Send(SciMsg.SCI_STYLESETITALIC, style, 1);
        }

        // ====================================================================
        //  Lexer selection
        // ====================================================================

        private void SelectLexer(Language language)
        {
            string lexillaName;
            int legacyId;
            LexerNamesFor(language, out lexillaName, out legacyId);

            if (language == Language.None || lexillaName == null)
            {
                if (NativeLoader.IsLegacySciLexer)
                    Send(SciMsg.SCI_SETLEXER, SciMsg.SCLEX_NULL);
                else
                    Send(SciMsg.SCI_SETILEXER, IntPtr.Zero, IntPtr.Zero);
                return;
            }

            if (NativeLoader.HasLexilla)
            {
                IntPtr lexer = NativeLoader.CreateLexer(lexillaName);
                if (lexer != IntPtr.Zero)
                {
                    Send(SciMsg.SCI_SETILEXER, IntPtr.Zero, lexer);
                }
                else
                {
                    // Unknown name — fall back to no lexer rather than crash.
                    Send(SciMsg.SCI_SETILEXER, IntPtr.Zero, IntPtr.Zero);
                    return;
                }
            }
            else if (NativeLoader.IsLegacySciLexer)
            {
                Send(SciMsg.SCI_SETLEXER, legacyId);
            }
            else
            {
                return; // no lexing available
            }

            ConfigureKeywords(language);

            if (_foldingEnabled)
            {
                SetLexerProperty("fold", "1");
                SetLexerProperty("fold.compact", "0");
                SetLexerProperty("fold.comment", "1");
                SetLexerProperty("fold.preprocessor", "1");
                SetLexerProperty("fold.html", "1");
            }
        }

        private static void LexerNamesFor(Language language, out string lexillaName, out int legacyId)
        {
            switch (language)
            {
                case Language.CSharp:
                case Language.Cpp: lexillaName = "cpp"; legacyId = SciMsg.SCLEX_CPP; break;
                case Language.Xml: lexillaName = "xml"; legacyId = SciMsg.SCLEX_XML; break;
                case Language.Html: lexillaName = "hypertext"; legacyId = SciMsg.SCLEX_HTML; break;
                case Language.Json: lexillaName = "json"; legacyId = SciMsg.SCLEX_JSON; break;
                case Language.Sql: lexillaName = "sql"; legacyId = SciMsg.SCLEX_SQL; break;
                case Language.Python: lexillaName = "python"; legacyId = SciMsg.SCLEX_PYTHON; break;
                default: lexillaName = null; legacyId = SciMsg.SCLEX_NULL; break;
            }
        }

        // ====================================================================
        //  Keywords
        // ====================================================================

        private void ConfigureKeywords(Language language)
        {
            switch (language)
            {
                case Language.CSharp:
                    SetKeywords(0,
                        "abstract as base bool break byte case catch char checked class const " +
                        "continue decimal default delegate do double else enum event explicit " +
                        "extern false finally fixed float for foreach goto if implicit in int " +
                        "interface internal is lock long namespace new null object operator out " +
                        "override params private protected public readonly ref return sbyte sealed " +
                        "short sizeof stackalloc static string struct switch this throw true try " +
                        "typeof uint ulong unchecked unsafe ushort using var virtual void volatile " +
                        "while async await dynamic nameof partial record when where yield init " +
                        "global required scoped");
                    SetKeywords(1,
                        "Console String Object Int32 Int64 Boolean Double Decimal DateTime TimeSpan " +
                        "List Dictionary IEnumerable IList Task Action Func Exception EventArgs " +
                        "Math Convert Guid Nullable StringBuilder Environment File Directory Path " +
                        "Encoding Regex Stream MemoryStream Tuple KeyValuePair CancellationToken");
                    break;

                case Language.Cpp:
                    SetKeywords(0,
                        "alignas alignof and and_eq asm auto bitand bitor bool break case catch " +
                        "char char16_t char32_t char8_t class compl concept const const_cast " +
                        "consteval constexpr constinit continue co_await co_return co_yield " +
                        "decltype default delete do double dynamic_cast else enum explicit export " +
                        "extern false final float for friend goto if inline int long mutable " +
                        "namespace new noexcept not not_eq nullptr operator or or_eq override " +
                        "private protected public register reinterpret_cast requires return short " +
                        "signed sizeof static static_assert static_cast struct switch template " +
                        "this thread_local throw true try typedef typeid typename union unsigned " +
                        "using virtual void volatile wchar_t while xor xor_eq");
                    SetKeywords(1,
                        "std string vector map set list deque array unique_ptr shared_ptr weak_ptr " +
                        "size_t int8_t int16_t int32_t int64_t uint8_t uint16_t uint32_t uint64_t " +
                        "ostream istream cout cin cerr endl pair tuple optional variant");
                    break;

                case Language.Sql:
                    SetKeywords(0,
                        "select insert update delete from where and or not null is in like between " +
                        "order by group having join inner left right full outer on as distinct " +
                        "union all exists case when then else end create table view index drop " +
                        "alter add column primary key foreign references constraint default check " +
                        "unique into values set begin commit rollback transaction declare cursor " +
                        "procedure function trigger if while return exec execute grant revoke " +
                        "truncate top limit offset asc desc with cte over partition row_number " +
                        "count sum avg min max cast convert coalesce isnull nullif");
                    SetKeywords(1,
                        "int bigint smallint tinyint bit decimal numeric money float real datetime " +
                        "datetime2 date time char varchar nvarchar nchar text ntext binary " +
                        "varbinary image uniqueidentifier xml");
                    break;

                case Language.Python:
                    SetKeywords(0,
                        "False None True and as assert async await break class continue def del " +
                        "elif else except finally for from global if import in is lambda nonlocal " +
                        "not or pass raise return try while with yield match case");
                    SetKeywords(1,
                        "abs all any bin bool bytes callable chr dict dir divmod enumerate eval " +
                        "filter float format frozenset getattr hasattr hash hex id input int " +
                        "isinstance issubclass iter len list map max min next object oct open ord " +
                        "pow print property range repr reversed round set setattr slice sorted " +
                        "staticmethod str sum super tuple type vars zip self");
                    break;

                case Language.Html:
                    SetKeywords(0,
                        "a abbr address area article aside audio b base bdi bdo blockquote body br " +
                        "button canvas caption cite code col colgroup data datalist dd del details " +
                        "dfn dialog div dl dt em embed fieldset figcaption figure footer form h1 h2 " +
                        "h3 h4 h5 h6 head header hgroup hr html i iframe img input ins kbd label " +
                        "legend li link main map mark meta meter nav noscript object ol optgroup " +
                        "option output p param picture pre progress q rp rt ruby s samp script " +
                        "section select small source span strong style sub summary sup table tbody " +
                        "td template textarea tfoot th thead time title tr track u ul var video wbr " +
                        "id class href src alt type name value rel target width height style lang");
                    break;

                case Language.Json:
                    SetKeywords(0, "true false null");
                    break;

                case Language.Xml:
                    // XML lexer needs no keywords.
                    break;
            }
        }

        // ====================================================================
        //  Style mapping per language
        // ====================================================================

        private void ApplyLanguageStyles(EditorTheme t)
        {
            switch (_language)
            {
                case Language.CSharp:
                case Language.Cpp:
                    ApplyCppStyles(t);
                    break;
                case Language.Xml:
                case Language.Html:
                    ApplyMarkupStyles(t);
                    break;
                case Language.Json:
                    ApplyJsonStyles(t);
                    break;
                case Language.Sql:
                    ApplySqlStyles(t);
                    break;
                case Language.Python:
                    ApplyPythonStyles(t);
                    break;
            }
        }

        private void ApplyCppStyles(EditorTheme t)
        {
            // SCE_C_* style numbers.
            SetStyle(1, t.Comment, italic: true);              // COMMENT
            SetStyle(2, t.Comment, italic: true);              // COMMENTLINE
            SetStyle(3, t.DocComment, italic: true);           // COMMENTDOC
            SetStyle(15, t.DocComment, italic: true);          // COMMENTLINEDOC
            SetStyle(4, t.Number);                             // NUMBER
            SetStyle(5, t.Keyword, bold: t.KeywordBold);       // WORD
            SetStyle(16, t.Keyword2);                          // WORD2
            SetStyle(6, t.String);                             // STRING
            SetStyle(7, t.Character);                          // CHARACTER
            SetStyle(9, t.Preprocessor);                       // PREPROCESSOR
            SetStyle(10, t.Operator);                          // OPERATOR
            SetStyle(11, t.Identifier);                        // IDENTIFIER
            SetStyle(12, t.Error);                             // STRINGEOL
            SetStyle(13, t.String);                            // VERBATIM (@"...")
            SetStyle(14, t.Keyword2);                          // REGEX
            SetStyle(19, t.TypeName);                          // GLOBALCLASS
        }

        private void ApplyMarkupStyles(EditorTheme t)
        {
            // SCE_H_* style numbers (shared by XML and HTML lexers).
            SetStyle(1, t.TagName, bold: t.KeywordBold);       // TAG
            SetStyle(2, t.TagName);                            // TAGUNKNOWN
            SetStyle(3, t.AttributeName);                      // ATTRIBUTE
            SetStyle(4, t.AttributeName);                      // ATTRIBUTEUNKNOWN
            SetStyle(5, t.Number);                             // NUMBER
            SetStyle(6, t.String);                             // DOUBLESTRING
            SetStyle(7, t.String);                             // SINGLESTRING
            SetStyle(8, t.Identifier);                         // OTHER
            SetStyle(9, t.Comment, italic: true);              // COMMENT
            SetStyle(10, t.Number);                            // ENTITY
            SetStyle(11, t.TagName);                           // TAGEND
            SetStyle(12, t.Preprocessor);                      // XMLSTART <?xml
            SetStyle(13, t.Preprocessor);                      // XMLEND ?>
            SetStyle(17, t.DocComment);                        // CDATA

            // Embedded JavaScript inside HTML (SCE_HJ_*).
            SetStyle(40, t.Identifier);                        // HJ_START
            SetStyle(41, t.Identifier);                        // HJ_DEFAULT
            SetStyle(42, t.Comment, italic: true);             // HJ_COMMENT
            SetStyle(43, t.Comment, italic: true);             // HJ_COMMENTLINE
            SetStyle(44, t.DocComment, italic: true);          // HJ_COMMENTDOC
            SetStyle(45, t.Number);                            // HJ_NUMBER
            SetStyle(46, t.Keyword, bold: t.KeywordBold);      // HJ_WORD? (keyword)
            SetStyle(47, t.Keyword);                           // HJ_KEYWORD
            SetStyle(48, t.String);                            // HJ_DOUBLESTRING
            SetStyle(49, t.String);                            // HJ_SINGLESTRING
        }

        private void ApplyJsonStyles(EditorTheme t)
        {
            // SCE_JSON_* style numbers.
            SetStyle(1, t.Number);                             // NUMBER
            SetStyle(2, t.String);                             // STRING
            SetStyle(3, t.Error);                              // STRINGEOL
            SetStyle(4, t.AttributeName);                      // PROPERTYNAME
            SetStyle(5, t.Keyword2);                           // ESCAPESEQUENCE
            SetStyle(6, t.Comment, italic: true);              // LINECOMMENT
            SetStyle(7, t.Comment, italic: true);              // BLOCKCOMMENT
            SetStyle(8, t.Operator);                           // OPERATOR
            SetStyle(9, t.Keyword2);                           // URI
            SetStyle(11, t.Keyword, bold: t.KeywordBold);      // KEYWORD (true/false/null)
            SetStyle(13, t.Error);                             // ERROR
        }

        private void ApplySqlStyles(EditorTheme t)
        {
            // SCE_SQL_* style numbers.
            SetStyle(1, t.Comment, italic: true);              // COMMENT
            SetStyle(2, t.Comment, italic: true);              // COMMENTLINE
            SetStyle(3, t.DocComment, italic: true);           // COMMENTDOC
            SetStyle(4, t.Number);                             // NUMBER
            SetStyle(5, t.Keyword, bold: t.KeywordBold);       // WORD (keywords)
            SetStyle(6, t.String);                             // STRING
            SetStyle(7, t.Character);                          // CHARACTER
            SetStyle(10, t.Operator);                          // OPERATOR
            SetStyle(11, t.Identifier);                        // IDENTIFIER
            SetStyle(15, t.Comment, italic: true);             // COMMENTLINEDOC
            SetStyle(16, t.Keyword2);                          // WORD2 (types)
            SetStyle(17, t.DocComment);                        // COMMENTDOCKEYWORD
            SetStyle(20, t.Keyword2);                          // USER1
        }

        private void ApplyPythonStyles(EditorTheme t)
        {
            // SCE_P_* style numbers.
            SetStyle(1, t.Comment, italic: true);              // COMMENTLINE
            SetStyle(2, t.Number);                             // NUMBER
            SetStyle(3, t.String);                             // STRING
            SetStyle(4, t.Character);                          // CHARACTER
            SetStyle(5, t.Keyword, bold: t.KeywordBold);       // WORD
            SetStyle(6, t.String);                             // TRIPLE
            SetStyle(7, t.String);                             // TRIPLEDOUBLE
            SetStyle(8, t.TypeName, bold: true);               // CLASSNAME
            SetStyle(9, t.Keyword2, bold: true);               // DEFNAME
            SetStyle(10, t.Operator);                          // OPERATOR
            SetStyle(11, t.Identifier);                        // IDENTIFIER
            SetStyle(12, t.Comment, italic: true);             // COMMENTBLOCK
            SetStyle(13, t.Error);                             // STRINGEOL
            SetStyle(14, t.Keyword2);                          // WORD2
            SetStyle(15, t.Preprocessor);                      // DECORATOR
        }
    }
}
