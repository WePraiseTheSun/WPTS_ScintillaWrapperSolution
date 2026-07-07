// ---------------------------------------------------------------------------
// Scintilla message, notification and constant definitions.
// Values are taken verbatim from Scintilla.h (Scintilla 5.x) and are stable
// across all Scintilla releases.
// ---------------------------------------------------------------------------
namespace ScintillaWrapper.Interop
{
    /// <summary>Scintilla SCI_* message identifiers used by the wrapper.</summary>
    public static class SciMsg
    {
        // --- Text retrieval and modification -------------------------------
        public const int SCI_ADDTEXT = 2001;
        public const int SCI_INSERTTEXT = 2003;
        public const int SCI_CLEARALL = 2004;
        public const int SCI_DELETERANGE = 2645;
        public const int SCI_CLEARDOCUMENTSTYLE = 2005;
        public const int SCI_GETLENGTH = 2006;
        public const int SCI_GETCHARAT = 2007;
        public const int SCI_GETCURRENTPOS = 2008;
        public const int SCI_GETANCHOR = 2009;
        public const int SCI_GETSTYLEAT = 2010;
        public const int SCI_SETTEXT = 2181;
        public const int SCI_GETTEXT = 2182;
        public const int SCI_GETTEXTLENGTH = 2183;
        public const int SCI_GETLINE = 2153;
        public const int SCI_GETLINECOUNT = 2154;
        public const int SCI_LINELENGTH = 2350;
        public const int SCI_APPENDTEXT = 2282;
        public const int SCI_REPLACESEL = 2170;
        public const int SCI_GETTEXTRANGE = 2162;

        // --- Undo / redo ----------------------------------------------------
        public const int SCI_REDO = 2011;
        public const int SCI_UNDO = 2176;
        public const int SCI_CANREDO = 2016;
        public const int SCI_CANUNDO = 2174;
        public const int SCI_EMPTYUNDOBUFFER = 2175;
        public const int SCI_SETUNDOCOLLECTION = 2012;
        public const int SCI_BEGINUNDOACTION = 2078;
        public const int SCI_ENDUNDOACTION = 2079;
        public const int SCI_SETSAVEPOINT = 2014;
        public const int SCI_GETMODIFY = 2159;

        // --- Clipboard ------------------------------------------------------
        public const int SCI_CUT = 2177;
        public const int SCI_COPY = 2178;
        public const int SCI_PASTE = 2179;
        public const int SCI_CLEAR = 2180;
        public const int SCI_CANPASTE = 2173;
        public const int SCI_SELECTALL = 2013;
        public const int SCI_COPYALLOWLINE = 2519;

        // --- Selection and caret -------------------------------------------
        public const int SCI_SETSEL = 2160;
        public const int SCI_GETSELTEXT = 2161;
        public const int SCI_SETSELECTIONSTART = 2142;
        public const int SCI_GETSELECTIONSTART = 2143;
        public const int SCI_SETSELECTIONEND = 2144;
        public const int SCI_GETSELECTIONEND = 2145;
        public const int SCI_SETEMPTYSELECTION = 2556;
        public const int SCI_GOTOLINE = 2024;
        public const int SCI_GOTOPOS = 2025;
        public const int SCI_SETANCHOR = 2026;
        public const int SCI_SETCURRENTPOS = 2141;
        public const int SCI_GETCOLUMN = 2129;
        public const int SCI_LINEFROMPOSITION = 2166;
        public const int SCI_POSITIONFROMLINE = 2167;
        public const int SCI_GETLINEENDPOSITION = 2136;
        public const int SCI_SCROLLCARET = 2169;
        public const int SCI_MOVECARETINSIDEVIEW = 2401;
        public const int SCI_WORDSTARTPOSITION = 2266;
        public const int SCI_WORDENDPOSITION = 2267;
        public const int SCI_POSITIONFROMPOINT = 2022;
        public const int SCI_CHOOSECARETX = 2399;

        // --- Multiple selection ---------------------------------------------
        public const int SCI_SETMULTIPLESELECTION = 2563;
        public const int SCI_GETMULTIPLESELECTION = 2564;
        public const int SCI_SETADDITIONALSELECTIONTYPING = 2565;
        public const int SCI_SETMULTIPASTE = 2614;
        public const int SCI_GETSELECTIONS = 2570;
        public const int SCI_CLEARSELECTIONS = 2571;
        public const int SCI_ADDSELECTION = 2573;
        public const int SCI_SETMAINSELECTION = 2574;
        public const int SCI_SETVIRTUALSPACEOPTIONS = 2596;
        public const int SC_MULTIPASTE_ONCE = 0;
        public const int SC_MULTIPASTE_EACH = 1;

        // --- Read-only -------------------------------------------------------
        public const int SCI_SETREADONLY = 2171;
        public const int SCI_GETREADONLY = 2140;

        // --- Styling ---------------------------------------------------------
        public const int SCI_GETENDSTYLED = 2028;
        public const int SCI_STARTSTYLING = 2032;
        public const int SCI_SETSTYLING = 2033;
        public const int SCI_STYLECLEARALL = 2050;
        public const int SCI_STYLESETFORE = 2051;
        public const int SCI_STYLESETBACK = 2052;
        public const int SCI_STYLESETBOLD = 2053;
        public const int SCI_STYLESETITALIC = 2054;
        public const int SCI_STYLESETSIZE = 2055;
        public const int SCI_STYLESETFONT = 2056;
        public const int SCI_STYLESETEOLFILLED = 2057;
        public const int SCI_STYLERESETDEFAULT = 2058;
        public const int SCI_STYLESETUNDERLINE = 2059;
        public const int SCI_COLOURISE = 4003;

        public const int STYLE_DEFAULT = 32;
        public const int STYLE_LINENUMBER = 33;
        public const int STYLE_BRACELIGHT = 34;
        public const int STYLE_BRACEBAD = 35;
        public const int STYLE_CONTROLCHAR = 36;
        public const int STYLE_INDENTGUIDE = 37;
        public const int STYLE_CALLTIP = 38;

        // --- Caret / caret line ----------------------------------------------
        public const int SCI_SETCARETFORE = 2069;
        public const int SCI_GETCARETFORE = 2138;
        public const int SCI_SETCARETLINEVISIBLE = 2096;
        public const int SCI_SETCARETLINEBACK = 2098;
        public const int SCI_SETCARETLINEBACKALPHA = 2470;
        public const int SCI_SETCARETWIDTH = 2188;
        public const int SCI_SETCARETPERIOD = 2076;

        // --- Selection colours ------------------------------------------------
        public const int SCI_SETSELFORE = 2067;
        public const int SCI_SETSELBACK = 2068;
        public const int SCI_SETSELALPHA = 2478;
        public const int SCI_SETSELEOLFILLED = 2480;

        // --- Whitespace ---------------------------------------------------------
        public const int SCI_SETVIEWWS = 2021;
        public const int SCI_GETVIEWWS = 2020;
        public const int SCI_SETWHITESPACEFORE = 2084;
        public const int SCI_SETWHITESPACEBACK = 2085;
        public const int SCI_SETWHITESPACESIZE = 2086;
        public const int SCWS_INVISIBLE = 0;
        public const int SCWS_VISIBLEALWAYS = 1;
        public const int SCWS_VISIBLEAFTERINDENT = 2;
        public const int SCWS_VISIBLEONLYININDENT = 3;

        // --- Tabs and indentation -----------------------------------------------
        public const int SCI_SETTABWIDTH = 2036;
        public const int SCI_GETTABWIDTH = 2121;
        public const int SCI_SETUSETABS = 2124;
        public const int SCI_GETUSETABS = 2125;
        public const int SCI_SETINDENT = 2122;
        public const int SCI_GETINDENT = 2123;
        public const int SCI_SETTABINDENTS = 2260;
        public const int SCI_SETBACKSPACEUNINDENTS = 2262;
        public const int SCI_SETINDENTATIONGUIDES = 2132;
        public const int SCI_GETINDENTATIONGUIDES = 2133;
        public const int SCI_SETLINEINDENTATION = 2126;
        public const int SCI_GETLINEINDENTATION = 2127;
        public const int SC_IV_NONE = 0;
        public const int SC_IV_REAL = 1;
        public const int SC_IV_LOOKFORWARD = 2;
        public const int SC_IV_LOOKBOTH = 3;

        // --- End of line ------------------------------------------------------
        public const int SCI_GETEOLMODE = 2030;
        public const int SCI_SETEOLMODE = 2031;
        public const int SCI_CONVERTEOLS = 2029;
        public const int SCI_SETVIEWEOL = 2356;
        public const int SC_EOL_CRLF = 0;
        public const int SC_EOL_CR = 1;
        public const int SC_EOL_LF = 2;

        // --- Word wrap ---------------------------------------------------------
        public const int SCI_SETWRAPMODE = 2268;
        public const int SCI_GETWRAPMODE = 2269;
        public const int SCI_SETWRAPVISUALFLAGS = 2460;
        public const int SC_WRAP_NONE = 0;
        public const int SC_WRAP_WORD = 1;
        public const int SC_WRAP_CHAR = 2;
        public const int SC_WRAP_WHITESPACE = 3;

        // --- Zoom -------------------------------------------------------------
        public const int SCI_ZOOMIN = 2333;
        public const int SCI_ZOOMOUT = 2334;
        public const int SCI_SETZOOM = 2373;
        public const int SCI_GETZOOM = 2374;

        // --- Margins ------------------------------------------------------------
        public const int SCI_SETMARGINTYPEN = 2240;
        public const int SCI_GETMARGINTYPEN = 2241;
        public const int SCI_SETMARGINWIDTHN = 2242;
        public const int SCI_GETMARGINWIDTHN = 2243;
        public const int SCI_SETMARGINMASKN = 2244;
        public const int SCI_GETMARGINMASKN = 2245;
        public const int SCI_SETMARGINSENSITIVEN = 2246;
        public const int SCI_SETMARGINCURSORN = 2248;
        public const int SCI_SETMARGINBACKN = 2250;
        public const int SCI_SETMARGINS = 2252;
        public const int SCI_TEXTWIDTH = 2276;
        public const int SCI_SETFOLDMARGINCOLOUR = 2290;
        public const int SCI_SETFOLDMARGINHICOLOUR = 2291;
        public const int SC_MARGIN_SYMBOL = 0;
        public const int SC_MARGIN_NUMBER = 1;
        public const int SC_MARGIN_BACK = 2;
        public const int SC_MARGIN_FORE = 3;
        public const int SC_MARGIN_TEXT = 4;
        public const int SC_MARGIN_RTEXT = 5;
        public const int SC_MARGIN_COLOUR = 6;
        public const uint SC_MASK_FOLDERS = 0xFE000000;

        // --- Markers -------------------------------------------------------------
        public const int SCI_MARKERDEFINE = 2040;
        public const int SCI_MARKERSETFORE = 2041;
        public const int SCI_MARKERSETBACK = 2042;
        public const int SCI_MARKERADD = 2043;
        public const int SCI_MARKERDELETE = 2044;
        public const int SCI_MARKERDELETEALL = 2045;
        public const int SCI_MARKERGET = 2046;
        public const int SCI_MARKERNEXT = 2047;
        public const int SCI_MARKERPREVIOUS = 2048;
        public const int SCI_MARKERSETALPHA = 2476;
        public const int SCI_MARKERENABLEHIGHLIGHT = 2293;

        public const int SC_MARK_CIRCLE = 0;
        public const int SC_MARK_ROUNDRECT = 1;
        public const int SC_MARK_ARROW = 2;
        public const int SC_MARK_SMALLRECT = 3;
        public const int SC_MARK_SHORTARROW = 4;
        public const int SC_MARK_EMPTY = 5;
        public const int SC_MARK_ARROWDOWN = 6;
        public const int SC_MARK_MINUS = 7;
        public const int SC_MARK_PLUS = 8;
        public const int SC_MARK_VLINE = 9;
        public const int SC_MARK_LCORNER = 10;
        public const int SC_MARK_TCORNER = 11;
        public const int SC_MARK_BOXPLUS = 12;
        public const int SC_MARK_BOXPLUSCONNECTED = 13;
        public const int SC_MARK_BOXMINUS = 14;
        public const int SC_MARK_BOXMINUSCONNECTED = 15;
        public const int SC_MARK_LCORNERCURVE = 16;
        public const int SC_MARK_TCORNERCURVE = 17;
        public const int SC_MARK_CIRCLEPLUS = 18;
        public const int SC_MARK_CIRCLEPLUSCONNECTED = 19;
        public const int SC_MARK_CIRCLEMINUS = 20;
        public const int SC_MARK_CIRCLEMINUSCONNECTED = 21;
        public const int SC_MARK_BACKGROUND = 22;
        public const int SC_MARK_DOTDOTDOT = 23;
        public const int SC_MARK_ARROWS = 24;
        public const int SC_MARK_FULLRECT = 26;
        public const int SC_MARK_LEFTRECT = 27;
        public const int SC_MARK_BOOKMARK = 31;

        public const int SC_MARKNUM_FOLDEREND = 25;
        public const int SC_MARKNUM_FOLDEROPENMID = 26;
        public const int SC_MARKNUM_FOLDERMIDTAIL = 27;
        public const int SC_MARKNUM_FOLDERTAIL = 28;
        public const int SC_MARKNUM_FOLDERSUB = 29;
        public const int SC_MARKNUM_FOLDER = 30;
        public const int SC_MARKNUM_FOLDEROPEN = 31;

        // --- Indicators -----------------------------------------------------------
        public const int SCI_INDICSETSTYLE = 2080;
        public const int SCI_INDICGETSTYLE = 2081;
        public const int SCI_INDICSETFORE = 2082;
        public const int SCI_INDICGETFORE = 2083;
        public const int SCI_INDICSETUNDER = 2510;
        public const int SCI_INDICSETALPHA = 2523;
        public const int SCI_INDICSETOUTLINEALPHA = 2558;
        public const int SCI_SETINDICATORCURRENT = 2500;
        public const int SCI_SETINDICATORVALUE = 2502;
        public const int SCI_INDICATORFILLRANGE = 2504;
        public const int SCI_INDICATORCLEARRANGE = 2505;
        public const int SCI_INDICATORVALUEAT = 2508;

        public const int INDIC_PLAIN = 0;
        public const int INDIC_SQUIGGLE = 1;
        public const int INDIC_TT = 2;
        public const int INDIC_DIAGONAL = 3;
        public const int INDIC_STRIKE = 4;
        public const int INDIC_HIDDEN = 5;
        public const int INDIC_BOX = 6;
        public const int INDIC_ROUNDBOX = 7;
        public const int INDIC_STRAIGHTBOX = 8;
        public const int INDIC_DASH = 9;
        public const int INDIC_DOTS = 10;
        public const int INDIC_SQUIGGLELOW = 11;
        public const int INDIC_DOTBOX = 12;
        public const int INDIC_FULLBOX = 16;
        public const int INDIC_TEXTFORE = 17;

        // --- Search and replace -----------------------------------------------------
        public const int SCI_SETTARGETSTART = 2190;
        public const int SCI_GETTARGETSTART = 2191;
        public const int SCI_SETTARGETEND = 2192;
        public const int SCI_GETTARGETEND = 2193;
        public const int SCI_REPLACETARGET = 2194;
        public const int SCI_REPLACETARGETRE = 2195;
        public const int SCI_SEARCHINTARGET = 2197;
        public const int SCI_SETSEARCHFLAGS = 2198;
        public const int SCI_GETSEARCHFLAGS = 2199;
        public const int SCI_TARGETWHOLEDOCUMENT = 2690;

        public const int SCFIND_NONE = 0;
        public const int SCFIND_WHOLEWORD = 0x2;
        public const int SCFIND_MATCHCASE = 0x4;
        public const int SCFIND_WORDSTART = 0x00100000;
        public const int SCFIND_REGEXP = 0x00200000;
        public const int SCFIND_POSIX = 0x00400000;
        public const int SCFIND_CXX11REGEX = 0x00800000;

        // --- Folding ---------------------------------------------------------------
        public const int SCI_VISIBLEFROMDOCLINE = 2220;
        public const int SCI_DOCLINEFROMVISIBLE = 2221;
        public const int SCI_SETFOLDLEVEL = 2222;
        public const int SCI_GETFOLDLEVEL = 2223;
        public const int SCI_GETLASTCHILD = 2224;
        public const int SCI_GETFOLDPARENT = 2225;
        public const int SCI_SHOWLINES = 2226;
        public const int SCI_HIDELINES = 2227;
        public const int SCI_GETLINEVISIBLE = 2228;
        public const int SCI_SETFOLDEXPANDED = 2229;
        public const int SCI_GETFOLDEXPANDED = 2230;
        public const int SCI_TOGGLEFOLD = 2231;
        public const int SCI_ENSUREVISIBLE = 2232;
        public const int SCI_SETFOLDFLAGS = 2233;
        public const int SCI_ENSUREVISIBLEENFORCEPOLICY = 2234;
        public const int SCI_FOLDALL = 2662;
        public const int SCI_FOLDCHILDREN = 2238;
        public const int SCI_EXPANDCHILDREN = 2239;
        public const int SCI_SETAUTOMATICFOLD = 2663;

        public const int SC_FOLDLEVELBASE = 0x400;
        public const int SC_FOLDLEVELWHITEFLAG = 0x1000;
        public const int SC_FOLDLEVELHEADERFLAG = 0x2000;
        public const int SC_FOLDLEVELNUMBERMASK = 0x0FFF;
        public const int SC_FOLDACTION_CONTRACT = 0;
        public const int SC_FOLDACTION_EXPAND = 1;
        public const int SC_FOLDACTION_TOGGLE = 2;
        public const int SC_FOLDFLAG_LINEAFTER_CONTRACTED = 0x0010;
        public const int SC_AUTOMATICFOLD_SHOW = 1;
        public const int SC_AUTOMATICFOLD_CLICK = 2;
        public const int SC_AUTOMATICFOLD_CHANGE = 4;

        // --- Autocompletion -----------------------------------------------------------
        public const int SCI_AUTOCSHOW = 2100;
        public const int SCI_AUTOCCANCEL = 2101;
        public const int SCI_AUTOCACTIVE = 2102;
        public const int SCI_AUTOCPOSSTART = 2103;
        public const int SCI_AUTOCCOMPLETE = 2104;
        public const int SCI_AUTOCSTOPS = 2105;
        public const int SCI_AUTOCSETSEPARATOR = 2106;
        public const int SCI_AUTOCSELECT = 2108;
        public const int SCI_AUTOCSETCANCELATSTART = 2110;
        public const int SCI_AUTOCSETFILLUPS = 2112;
        public const int SCI_AUTOCSETCHOOSESINGLE = 2113;
        public const int SCI_AUTOCSETIGNORECASE = 2115;
        public const int SCI_USERLISTSHOW = 2117;
        public const int SCI_AUTOCSETAUTOHIDE = 2118;
        public const int SCI_AUTOCSETDROPRESTOFWORD = 2270;
        public const int SCI_AUTOCSETMAXWIDTH = 2208;
        public const int SCI_AUTOCSETMAXHEIGHT = 2210;
        public const int SCI_AUTOCSETORDER = 2660;
        public const int SC_ORDER_PRESORTED = 0;
        public const int SC_ORDER_PERFORMSORT = 1;

        // --- Call tips ------------------------------------------------------------------
        public const int SCI_CALLTIPSHOW = 2200;
        public const int SCI_CALLTIPCANCEL = 2201;
        public const int SCI_CALLTIPACTIVE = 2202;
        public const int SCI_CALLTIPPOSSTART = 2203;
        public const int SCI_CALLTIPSETHLT = 2204;
        public const int SCI_CALLTIPSETBACK = 2205;
        public const int SCI_CALLTIPSETFORE = 2206;
        public const int SCI_CALLTIPSETFOREHLT = 2207;
        public const int SCI_CALLTIPUSESTYLE = 2212;

        // --- Brace matching -----------------------------------------------------------
        public const int SCI_BRACEHIGHLIGHT = 2351;
        public const int SCI_BRACEBADLIGHT = 2352;
        public const int SCI_BRACEMATCH = 2353;
        public const int INVALID_POSITION = -1;

        // --- Lexer ----------------------------------------------------------------------
        public const int SCI_SETLEXER = 4001;
        public const int SCI_GETLEXER = 4002;
        public const int SCI_SETPROPERTY = 4004;
        public const int SCI_SETKEYWORDS = 4005;
        public const int SCI_SETLEXERLANGUAGE = 4006;
        public const int SCI_SETILEXER = 4033;

        public const int SCLEX_CONTAINER = 0;
        public const int SCLEX_NULL = 1;
        public const int SCLEX_PYTHON = 2;
        public const int SCLEX_CPP = 3;
        public const int SCLEX_HTML = 4;
        public const int SCLEX_XML = 5;
        public const int SCLEX_SQL = 7;
        public const int SCLEX_JSON = 120;

        // --- Misc -------------------------------------------------------------------------
        public const int SCI_GETDIRECTFUNCTION = 2184;
        public const int SCI_GETDIRECTPOINTER = 2185;
        public const int SCI_SETCODEPAGE = 2037;
        public const int SCI_GETCODEPAGE = 2139;
        public const int SC_CP_UTF8 = 65001;
        public const int SCI_SETBUFFEREDDRAW = 2035;
        public const int SCI_SETTECHNOLOGY = 2630;
        public const int SC_TECHNOLOGY_DEFAULT = 0;
        public const int SC_TECHNOLOGY_DIRECTWRITE = 1;
        public const int SCI_SETMOUSEDWELLTIME = 2264;
        public const int SCI_SETSCROLLWIDTH = 2274;
        public const int SCI_SETSCROLLWIDTHTRACKING = 2516;
        public const int SCI_SETHSCROLLBAR = 2130;
        public const int SCI_LINESONSCREEN = 2370;
        public const int SCI_SETFIRSTVISIBLELINE = 2613;
        public const int SCI_GETFIRSTVISIBLELINE = 2152;
        public const int SCI_SETEXTRAASCENT = 2525;
        public const int SCI_SETEXTRADESCENT = 2527;
        public const int SCI_SETMODEVENTMASK = 2359;
    }

    /// <summary>Scintilla SCN_* notification codes.</summary>
    public static class SciNotify
    {
        public const uint SCN_STYLENEEDED = 2000;
        public const uint SCN_CHARADDED = 2001;
        public const uint SCN_SAVEPOINTREACHED = 2002;
        public const uint SCN_SAVEPOINTLEFT = 2003;
        public const uint SCN_MODIFYATTEMPTRO = 2004;
        public const uint SCN_KEY = 2005;
        public const uint SCN_DOUBLECLICK = 2006;
        public const uint SCN_UPDATEUI = 2007;
        public const uint SCN_MODIFIED = 2008;
        public const uint SCN_MACRORECORD = 2009;
        public const uint SCN_MARGINCLICK = 2010;
        public const uint SCN_NEEDSHOWN = 2011;
        public const uint SCN_PAINTED = 2013;
        public const uint SCN_USERLISTSELECTION = 2014;
        public const uint SCN_DWELLSTART = 2016;
        public const uint SCN_DWELLEND = 2017;
        public const uint SCN_ZOOM = 2018;
        public const uint SCN_HOTSPOTCLICK = 2019;
        public const uint SCN_HOTSPOTDOUBLECLICK = 2020;
        public const uint SCN_CALLTIPCLICK = 2021;
        public const uint SCN_AUTOCSELECTION = 2022;
        public const uint SCN_INDICATORCLICK = 2023;
        public const uint SCN_INDICATORRELEASE = 2024;
        public const uint SCN_AUTOCCANCELLED = 2025;
        public const uint SCN_AUTOCCHARDELETED = 2026;
        public const uint SCN_FOCUSIN = 2028;
        public const uint SCN_FOCUSOUT = 2029;
        public const uint SCN_AUTOCCOMPLETED = 2030;
        public const uint SCN_MARGINRIGHTCLICK = 2031;

        // SCN_UPDATEUI 'updated' flags
        public const int SC_UPDATE_CONTENT = 0x1;
        public const int SC_UPDATE_SELECTION = 0x2;
        public const int SC_UPDATE_V_SCROLL = 0x4;
        public const int SC_UPDATE_H_SCROLL = 0x8;

        // SCN_MODIFIED 'modificationType' flags
        public const int SC_MOD_INSERTTEXT = 0x01;
        public const int SC_MOD_DELETETEXT = 0x02;
        public const int SC_MOD_CHANGESTYLE = 0x04;
        public const int SC_MOD_CHANGEFOLD = 0x08;
        public const int SC_PERFORMED_USER = 0x10;
        public const int SC_PERFORMED_UNDO = 0x20;
        public const int SC_PERFORMED_REDO = 0x40;
        public const int SC_MOD_CHANGEMARKER = 0x200;
        public const int SC_MOD_BEFOREINSERT = 0x400;
        public const int SC_MOD_BEFOREDELETE = 0x800;
    }
}
