using System.Drawing;

namespace ScintillaWrapper
{
    /// <summary>
    /// A complete colour scheme for the editor: base colours plus a palette
    /// of syntax colours the language configurator maps onto lexer styles.
    /// Instances are plain data — create your own for custom themes.
    /// </summary>
    public class EditorTheme
    {
        public string Name { get; set; }

        // --- Base editor colours -------------------------------------------
        public Color DefaultFore { get; set; }
        public Color DefaultBack { get; set; }
        public Color CaretColor { get; set; }
        public Color CaretLineBack { get; set; }
        public Color SelectionBack { get; set; }
        public Color LineNumberFore { get; set; }
        public Color LineNumberBack { get; set; }
        public Color IndentGuide { get; set; }
        public Color BraceMatchFore { get; set; }
        public Color BraceBadFore { get; set; }
        public Color WhitespaceFore { get; set; }
        public Color FoldMarginBack { get; set; }
        public Color FoldMarkerFore { get; set; }
        public Color FoldMarkerBack { get; set; }
        public Color CallTipFore { get; set; }
        public Color CallTipBack { get; set; }

        // --- Syntax palette --------------------------------------------------
        public Color Keyword { get; set; }
        public Color Keyword2 { get; set; }
        public Color Comment { get; set; }
        public Color DocComment { get; set; }
        public Color String { get; set; }
        public Color Character { get; set; }
        public Color Number { get; set; }
        public Color Operator { get; set; }
        public Color Preprocessor { get; set; }
        public Color Identifier { get; set; }
        public Color TypeName { get; set; }
        public Color TagName { get; set; }
        public Color AttributeName { get; set; }
        public Color Error { get; set; }

        public bool KeywordBold { get; set; }

        /// <summary>Creates a shallow copy (handy as a base for custom themes).</summary>
        public EditorTheme Clone()
        {
            return (EditorTheme)MemberwiseClone();
        }

        // ====================================================================
        //  Built-in themes
        // ====================================================================

        /// <summary>Neutral light theme.</summary>
        public static EditorTheme Light
        {
            get
            {
                return new EditorTheme
                {
                    Name = "Light",
                    DefaultFore = Color.FromArgb(30, 30, 30),
                    DefaultBack = Color.White,
                    CaretColor = Color.Black,
                    CaretLineBack = Color.FromArgb(232, 242, 254),
                    SelectionBack = Color.FromArgb(173, 214, 255),
                    LineNumberFore = Color.FromArgb(43, 145, 175),
                    LineNumberBack = Color.FromArgb(245, 245, 245),
                    IndentGuide = Color.FromArgb(220, 220, 220),
                    BraceMatchFore = Color.FromArgb(0, 100, 0),
                    BraceBadFore = Color.Red,
                    WhitespaceFore = Color.FromArgb(190, 190, 190),
                    FoldMarginBack = Color.FromArgb(245, 245, 245),
                    FoldMarkerFore = Color.FromArgb(90, 90, 90),
                    FoldMarkerBack = Color.White,
                    CallTipFore = Color.FromArgb(60, 60, 60),
                    CallTipBack = Color.FromArgb(255, 255, 225),

                    Keyword = Color.FromArgb(0, 0, 255),
                    Keyword2 = Color.FromArgb(43, 145, 175),
                    Comment = Color.FromArgb(0, 128, 0),
                    DocComment = Color.FromArgb(0, 128, 128),
                    String = Color.FromArgb(163, 21, 21),
                    Character = Color.FromArgb(163, 21, 21),
                    Number = Color.FromArgb(176, 0, 176),
                    Operator = Color.FromArgb(60, 60, 60),
                    Preprocessor = Color.FromArgb(128, 128, 128),
                    Identifier = Color.FromArgb(30, 30, 30),
                    TypeName = Color.FromArgb(43, 145, 175),
                    TagName = Color.FromArgb(128, 0, 0),
                    AttributeName = Color.FromArgb(255, 0, 0),
                    Error = Color.Red,
                    KeywordBold = false
                };
            }
        }

        /// <summary>General-purpose dark theme.</summary>
        public static EditorTheme Dark
        {
            get
            {
                return new EditorTheme
                {
                    Name = "Dark",
                    DefaultFore = Color.FromArgb(220, 220, 220),
                    DefaultBack = Color.FromArgb(30, 30, 30),
                    CaretColor = Color.FromArgb(240, 240, 240),
                    CaretLineBack = Color.FromArgb(45, 45, 48),
                    SelectionBack = Color.FromArgb(38, 79, 120),
                    LineNumberFore = Color.FromArgb(140, 140, 140),
                    LineNumberBack = Color.FromArgb(37, 37, 38),
                    IndentGuide = Color.FromArgb(64, 64, 64),
                    BraceMatchFore = Color.FromArgb(255, 215, 0),
                    BraceBadFore = Color.FromArgb(255, 80, 80),
                    WhitespaceFore = Color.FromArgb(90, 90, 90),
                    FoldMarginBack = Color.FromArgb(37, 37, 38),
                    FoldMarkerFore = Color.FromArgb(160, 160, 160),
                    FoldMarkerBack = Color.FromArgb(30, 30, 30),
                    CallTipFore = Color.FromArgb(220, 220, 220),
                    CallTipBack = Color.FromArgb(60, 60, 60),

                    Keyword = Color.FromArgb(86, 156, 214),
                    Keyword2 = Color.FromArgb(78, 201, 176),
                    Comment = Color.FromArgb(87, 166, 74),
                    DocComment = Color.FromArgb(96, 139, 78),
                    String = Color.FromArgb(214, 157, 133),
                    Character = Color.FromArgb(214, 157, 133),
                    Number = Color.FromArgb(181, 206, 168),
                    Operator = Color.FromArgb(200, 200, 200),
                    Preprocessor = Color.FromArgb(155, 155, 155),
                    Identifier = Color.FromArgb(220, 220, 220),
                    TypeName = Color.FromArgb(78, 201, 176),
                    TagName = Color.FromArgb(86, 156, 214),
                    AttributeName = Color.FromArgb(156, 220, 254),
                    Error = Color.FromArgb(255, 80, 80),
                    KeywordBold = false
                };
            }
        }

        /// <summary>Visual Studio (blue-accent light) theme.</summary>
        public static EditorTheme VisualStudio
        {
            get
            {
                var t = Light;
                t.Name = "Visual Studio";
                t.CaretLineBack = Color.FromArgb(239, 245, 251);
                t.LineNumberFore = Color.FromArgb(43, 145, 175);
                t.LineNumberBack = Color.White;
                t.FoldMarginBack = Color.White;
                t.Keyword = Color.FromArgb(0, 0, 255);
                t.Keyword2 = Color.FromArgb(43, 145, 175);
                t.TypeName = Color.FromArgb(43, 145, 175);
                t.Comment = Color.FromArgb(0, 128, 0);
                t.String = Color.FromArgb(163, 21, 21);
                t.Number = Color.FromArgb(0, 0, 0);
                t.Preprocessor = Color.FromArgb(111, 0, 138);
                return t;
            }
        }

        /// <summary>Monokai theme.</summary>
        public static EditorTheme Monokai
        {
            get
            {
                return new EditorTheme
                {
                    Name = "Monokai",
                    DefaultFore = Color.FromArgb(248, 248, 242),
                    DefaultBack = Color.FromArgb(39, 40, 34),
                    CaretColor = Color.FromArgb(248, 248, 240),
                    CaretLineBack = Color.FromArgb(62, 61, 50),
                    SelectionBack = Color.FromArgb(73, 72, 62),
                    LineNumberFore = Color.FromArgb(144, 144, 138),
                    LineNumberBack = Color.FromArgb(39, 40, 34),
                    IndentGuide = Color.FromArgb(70, 71, 65),
                    BraceMatchFore = Color.FromArgb(253, 151, 31),
                    BraceBadFore = Color.FromArgb(249, 38, 114),
                    WhitespaceFore = Color.FromArgb(90, 90, 85),
                    FoldMarginBack = Color.FromArgb(39, 40, 34),
                    FoldMarkerFore = Color.FromArgb(144, 144, 138),
                    FoldMarkerBack = Color.FromArgb(39, 40, 34),
                    CallTipFore = Color.FromArgb(248, 248, 242),
                    CallTipBack = Color.FromArgb(62, 61, 50),

                    Keyword = Color.FromArgb(249, 38, 114),
                    Keyword2 = Color.FromArgb(102, 217, 239),
                    Comment = Color.FromArgb(117, 113, 94),
                    DocComment = Color.FromArgb(117, 113, 94),
                    String = Color.FromArgb(230, 219, 116),
                    Character = Color.FromArgb(230, 219, 116),
                    Number = Color.FromArgb(174, 129, 255),
                    Operator = Color.FromArgb(249, 38, 114),
                    Preprocessor = Color.FromArgb(166, 226, 46),
                    Identifier = Color.FromArgb(248, 248, 242),
                    TypeName = Color.FromArgb(102, 217, 239),
                    TagName = Color.FromArgb(249, 38, 114),
                    AttributeName = Color.FromArgb(166, 226, 46),
                    Error = Color.FromArgb(249, 38, 114),
                    KeywordBold = false
                };
            }
        }
    }
}
