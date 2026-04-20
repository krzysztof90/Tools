using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Tools.Enums;

namespace Tools
{
    public static class StringOperations
    {
        //TODO all html characters & letters
        //TODO System.Web.HttpUtility.HtmlEncode
        private static readonly Dictionary<char, string> normalization = new Dictionary<char, string>() { { 'ą', "a" }, { 'ä', "a" }, { 'á', "a" }, { 'ã', "a" }, { 'å', "a" }, { 'â', "a" }, { 'à', "a" }, { 'ā', "a" }, { 'ć', "c" }, { 'č', "c" }, { 'ç', "c" }, { 'ę', "e" }, { 'é', "e" }, { 'è', "e" }, { 'ë', "e" }, { 'ê', "e" }, { 'í', "i" }, { 'ı', "i" }, { 'î', "i" }, { 'ł', "l" }, { 'ń', "n" }, { 'ñ', "n" }, { 'ó', "o" }, { 'ö', "o" }, { 'ø', "o" }, { 'ô', "o" }, { 'ü', "u" }, { 'ú', "u" }, { 'ś', "s" }, { 'š', "s" }, { 'ß', "ss" }, { 'ş', "s" }, { 'ť', "t" }, { 'ý', "y" }, { 'ź', "z" }, { 'ż', "z" }, { 'ž', "z" } };
        private static readonly Dictionary<char, string> htmlNormalizationForeignLetters = new Dictionary<char, string>() { { 'Ą', "&#x104;" }, { 'ą', "&#x105;" }, { 'Ć', "&#x106;" }, { 'ć', "&#x107;" }, { 'Ę', "&#x118;" }, { 'ę', "&#x119;" }, { 'Ł', "&#x141;" }, { 'ł', "&#x142;" }, { 'Ń', "&#x143;" }, { 'ń', "&#x144;" }, { 'Ó', "&#xD3;" }, { 'ó', "&#xF3;" }, { 'Ś', "&#x158;" }, { 'ś', "&#x15B;" }, { 'Ź', "&#x179;" }, { 'ź', "&#x17A;" }, { 'Ż', "&#x17B;" }, { 'ż', "&#x17C;" } ,
            {'Å', "&Aring;" } };
        private static readonly List<(string, char, HtmlBodyUrl)> htmlNormalizationCharacters = new List<(string, char, HtmlBodyUrl)>() {
                {(@"\/", '/', HtmlBodyUrl.Url )},
                {("/", '/', HtmlBodyUrl.Body )},
                {("&quot;", '"', HtmlBodyUrl.Body)},
                //TODO non-breaking-space 
                {("&nbsp;", ' ', HtmlBodyUrl.Url)},
                {("&#39;", '\'', HtmlBodyUrl.Both)},
                {("&#039;", '\'', HtmlBodyUrl.Both)},
                {("&amp;", '&', HtmlBodyUrl.Both)},
                //TODO napewno?
                {("%0D", '\r', HtmlBodyUrl.Both)},
                //TODO napewno?
                {("%0A", '\n', HtmlBodyUrl.Both)},
                //TODO użyć HtmlBodyUrl tutaj
                {("%20", ' ', HtmlBodyUrl.Body)},
                {("%2C", ',', HtmlBodyUrl.Both)},
                {("%3A", ':', HtmlBodyUrl.Both)},
        };
        private static readonly Dictionary<char, string> htmlSpecialNormalization = new Dictionary<char, string>() { { 'À', "&Agrave;" }, { 'à', "&agrave;" }, { 'Á', "&Aacute;" }, { 'á', "&aacute;" }, { 'Â', "&Acirc;" }, { 'â', "&acirc;" }, { 'Ã', "&Atilde;" }, { 'ã', "&atilde;" }, { 'Ä', "&Auml;" }, { 'ä', "&auml;" }, { 'Å', "&Aring;" }, { 'å', "&aring;" }, { 'Æ', "&AElig;" }, { 'æ', "&aelig;" }, { 'Ç', "&Ccedil;" }, { 'ç', "&ccedil;" }, { 'È', "&Egrave;" }, { 'è', "&egrave;" }, { 'É', "&Eacute;" }, { 'é', "&eacute;" }, { 'Ê', "&Ecirc;" }, { 'ê', "&ecirc;" }, { 'Ë', "&Euml;" }, { 'ë', "&euml;" }, { 'Ì', "&Igrave;" }, { 'ì', "&igrave;" }, { 'Í', "&Iacute;" }, { 'í', "&iacute;" }, { 'Î', "&Icirc;" }, { 'î', "&icirc;" }, { 'Ï', "&Iuml;" }, { 'ï', "&iuml;" }, { 'Ñ', "&Ntilde;" }, { 'ñ', "&ntilde;" }, { 'Ò', "&Ograve;" }, { 'ò', "&ograve;" }, { 'Ó', "&Oacute;" }, { 'ó', "&oacute;" }, { 'Ô', "&Ocirc;" }, { 'ô', "&ocirc;" }, { 'Õ', "&Otilde;" }, { 'õ', "&otilde;" }, { 'Ö', "&Ouml;" }, { 'ö', "&ouml;" }, { 'Ø', "&Oslash;" }, { 'ø', "&oslash;" }, { 'Ù', "&Ugrave;" }, { 'ù', "&ugrave;" }, { 'Ú', "&Uacute;" }, { 'ú', "&uacute;" }, { 'Û', "&Ucirc;" }, { 'û', "&ucirc;" }, { 'Ü', "&Uuml;" }, { 'ü', "&uuml;" }, { 'Ý', "&Yacute;" }, { 'ý', "&yacute;" }, { 'ß', "&szlig;" }, { 'ÿ', "&yuml;" } };
        private static readonly Dictionary<char, string> unicodeNormalizationForeignLetters = new Dictionary<char, string>() { { 'Ą', "&#260;" }, { 'ą', "&#261;" }, { 'Ć', "&#262;" }, { 'ć', "&#263;" }, { 'Ę', "&#280;" }, { 'ę', "&#281;" }, { 'Ł', "&#321;" }, { 'ł', "&#322;" }, { 'Ń', "&#323;" }, { 'ń', "&#324;" }, { 'Ó', "&#211;" }, { 'ó', "&#243;" }, { 'Ś', "&#346;" }, { 'ś', "&#347;" }, { 'Ź', "&#377;" }, { 'ź', "&#378;" }, { 'Ż', "&#379;" }, { 'ż', "&#380;" } };
        private static readonly Dictionary<string, char> unicodeNormalizationCharacters = new Dictionary<string, char>() { };
        private static readonly Dictionary<char, string> unicodeCNormalizationForeignLetters = new Dictionary<char, string>() { { 'Ą', @"\u0104" }, { 'ą', @"\u0105" }, { 'Ć', @"\u0106" }, { 'ć', @"\u0107" }, { 'Ę', @"\u0118" }, { 'ę', @"\u0119" }, { 'Ł', @"\u0141" }, { 'ł', @"\u0142" }, { 'Ń', @"\u0143" }, { 'ń', @"\u0144" }, { 'Ó', @"\u00D3" }, { 'ó', @"\u00F3" }, { 'Ś', @"\u015A" }, { 'ś', @"\u015B" }, { 'Ź', @"\u0179" }, { 'ź', @"\u017A" }, { 'Ż', @"\u017B" }, { 'ż', @"\u017C" } };
        private static readonly Dictionary<string, char> unicodeCNormalizationCharacters = new Dictionary<string, char>() {
            { @"\u0040", '@' },
            {@"\/", '/' }
        };
        private static readonly Dictionary<char, string> unicodeUTF8NormalizationForeignLetters = new Dictionary<char, string>() { { 'Ą', "%C4%84" }, { 'ą', "%C4%85" }, { 'Ć', "%C4%86" }, { 'ć', "%C4%87" }, { 'Ę', "%C4%98" }, { 'ę', "%C4%99" }, { 'Ł', " %C5%81" }, { 'ł', "%C5%82" }, { 'Ń', "%C5%83" }, { 'ń', "%C5%84" }, { 'Ó', "%C3%93" }, { 'ó', "%C3%B3" }, { 'Ś', "%C5%9A" }, { 'ś', "%C5%9B" }, { 'Ź', "%C5%B9" }, { 'ź', "%C5%BA" }, { 'Ż', "%C5%BB" }, { 'ż', "%C5%BC" }
            , { 'ä', "%C3%A4" }, { 'Ç', "%C3%87" }, { 'ç', "%C3%A7" }, { 'ğ', "%C4%9F" },{ 'İ', "%C4%B0" },{ 'ı', "%C4%B1" }, { 'Ö', "%C3%96" },{ 'ö', "%C3%B6" },{ 'Ş', "%C5%9E" }, { 'ş', "%C5%9F" }, { 'ú', "%C3%BA" }, { 'ü', "%C3%BC" }
            , { 'А', "%D0%90" },{ 'а', "%D0%B0" },{ 'Б', "%D0%91" },{ 'б', "%D0%B1" },{ 'В', "%D0%92" },{ 'в', "%D0%B2" },{ 'Г', "%D0%93" },{ 'г', "%D0%B3" },{ 'Ґ', "%D2%90" },{ 'ґ', "%D2%91" },{ 'Д', "%D0%94" }, { 'д', "%D0%B4" },{ 'Е', "%D0%95" }, { 'е', "%D0%B5" }, { 'Є', "%D0%84" }, { 'є', "%D1%94" },{ 'Ж', "%D0%96" },{ 'ж', "%D0%B6" },{ 'З', "%D0%97" }, { 'з', "%D0%B7" },{ 'И', "%D0%98" }, { 'и', "%D0%B8" },{ 'І', "%D0%86" }, { 'і', "%D1%96" },{ 'Ї', "%D0%87" }, { 'ї', "%D1%97" },{ 'Й', "%D0%99" },{ 'й', "%D0%B9" },{ 'К', "%D0%9A" }, { 'к', "%D0%BA" },{ 'Л', "%D0%9B" }, { 'л', "%D0%BB" },{ 'М', "%D0%9C" }, { 'м', "%D0%BC" },{ 'Н', "%D0%9D" }, { 'н', "%D0%BD" }, { 'О', "%D0%9E" }, { 'о', "%D0%BE" }, { 'П', "%D0%9F" }, { 'п', "%D0%BF" }, { 'Р', "%D0%A0" }, { 'р', "%D1%80" },{ 'С', "%D0%A1" }, { 'с', "%D1%81" },{ 'Т', "%D0%A2" }, { 'т', "%D1%82" },{ 'У', "%D0%A3" },  { 'у', "%D1%83" },{ 'Ф', "%D0%A4" },{ 'ф', "%D1%84" },{ 'Х', "%D0%A5" },{ 'х', "%D1%85" },{ 'Ц', "%D0%A6" },{ 'ц', "%D1%86" },{ 'Ч', "%D0%A7" },{ 'ч', "%D1%87" },{ 'Ш', "%D0%A8" },{ 'ш', "%D1%88" } ,{ 'Щ', "%D0%A9" },{ 'щ', "%D1%89" } ,{ 'Ь', "%D0%AC" },{ 'ь', "%D1%8C" } ,{ 'Ю', "%D0%AE" },{ 'ю', "%D1%8E" } ,{ 'Я', "%D0%AF" },{ 'я', "%D1%8F" },{ '’', "%E2%80%99" } };
        private static readonly Dictionary<char, string> unicodeUTF8NormalizationCharacters = new Dictionary<char, string>() {
            { '\r', "%0D" },
            { '\n', "%0A" },
            { ' ', "%20" },
            {'\"', "%22" },
            { ',', "%2C" },
            { '/', "%2F" },
            { ':', "%3A" },
            { ';', "%3B" },
            { '{', "%7B" },
            { '|', "%7C" },
            { '}', "%7D" },
            { '–', "%E2%80%93" },
            { '„', "%E2%80%9E" },
            { '”', "%E2%80%9D" },
        };
        private static readonly List<char> htmlCharactersToEscape = new List<char>() { '/', '\"' };
        public static readonly char[] separatorChars = new char[] { ' ', '(', ')', '[', ']', '{', '}', '\\', '/', ',', '.', '?', ':', ';', '#', '!', '@', '"', '\'', '$', '%', '^', '&', '|', '*', '+', '-', '<', '>' };

        public static bool IsAnyEx(this string text, IEnumerable<string> phrases, bool ignoreCase = false, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false)
        {
            bool result = false;

            ProcessPhrasesEquals(text, phrases,
                (bool equals) => { return equals; },
                (string phrase) => { result = true; },
                true,
                ignoreCase, ignorePunctuations, ignorePolishLetters, trim);

            return result;
        }

        public static bool ContainsAnyEx(this string text, IEnumerable<string> phrases, bool ignoreCase = false, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false, bool matchWholeWord = false)
        {
            bool result = false;

            ProcessPhrasesContains(text, phrases,
                (bool contains) => { return contains; },
                (string phrase, IEnumerable<int> foundIndexes) => { result = true; },
                true,
                false,
                ignoreCase, ignorePunctuations, ignorePolishLetters, trim, matchWholeWord);

            return result;
        }

        public static bool ContainsAnyWhichEx(this string text, IEnumerable<string> phrases, out string which, out int position, bool ignoreCase = false, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false, bool matchWholeWord = false)
        {
            bool result = false;
            string whichLocal = null;
            int positionLocal = -1;

            ProcessPhrasesContains(text, phrases,
                (bool contains) => { return contains; },
                (string phrase, IEnumerable<int> foundIndexes) => { result = true; whichLocal = phrase; positionLocal = foundIndexes.First(); },
                true,
                false,
                ignoreCase, ignorePunctuations, ignorePolishLetters, trim, matchWholeWord);

            which = whichLocal;
            position = positionLocal;
            return result;
        }

        public static bool ContainsAllEx(this string text, IEnumerable<string> phrases, bool ignoreCase = false, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false, bool matchWholeWord = false)
        {
            bool result = true;

            ProcessPhrasesContains(text, phrases,
                (bool contains) => { return !contains; },
                (string phrase, IEnumerable<int> foundIndexes) => { result = false; },
                true,
                false,
                ignoreCase, ignorePunctuations, ignorePolishLetters, trim, matchWholeWord);

            return result;
        }

        public static List<string> GetAllEx(this string text, IEnumerable<string> phrases, bool includeDuplicates, bool ignoreCase = false, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false, bool matchWholeWord = false)
        {
            List<(int position, string phrase)> result = new List<(int, string)>();

            ProcessPhrasesContains(text, phrases,
                (bool contains) => { return contains; },
                (string phrase, IEnumerable<int> foundIndexes) =>
                {
                    //for (int i = 0; i < foundIndexes.Count(); i++)
                    foreach (int index in foundIndexes)
                        result.Add((index, text.Substring(index, phrase.Length)));
                },
                false,
                includeDuplicates,
                ignoreCase, ignorePunctuations, ignorePolishLetters, trim, matchWholeWord);

            return result.OrderBy(f => f.position).Select(f => f.phrase).ToList();
        }

        public static bool IsAny(this char character, IEnumerable<char> values)
        {
            return values.Contains(character);
        }

        public static int IndexOfEx(this string text, string value, bool ignoreCase = false)
        {
            return IndexOfEx(text, value, 0, ignoreCase);
        }

        public static int IndexOfEx(this string text, string value, int startIndex = 0, bool ignoreCase = false)
        {
            return IndexOfEx(text, value, startIndex, -1, ignoreCase);
        }

        //TODO matchWholeWord
        public static int IndexOfEx(this string text, string value, int startIndex = 0, int endIndex = -1, bool ignoreCase = false)
        {
            int endIndexMain = endIndex;
            if (endIndexMain == -1)
                endIndexMain = text.Length - 1;
            int count = endIndexMain - startIndex + value.Length;
            if (count == -1)
                count = 0;
            if (startIndex + count > text.Length)
                count = text.Length - startIndex;
            return text.IndexOf(value, startIndex, count, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }

        public static IEnumerable<int> IndexesOfEx(this string text, string value, bool ignoreCase = false, bool matchWholeWord = false)
        {
            //TODO to samo co w ContainsEx
            int foundIndex = -1;
            while ((foundIndex = text.IndexOfEx(value, foundIndex + 1, ignoreCase)) != -1)
                if (!matchWholeWord || text.MatchesWholeWord(value, foundIndex))
                    yield return foundIndex;
        }

        public static int LastIndexOfEx(this string text, string value, int startIndex, bool ignoreCase = false)
        {
            return LastIndexOfEx(text, value, startIndex, 0, ignoreCase);
        }

        public static int LastIndexOfEx(this string text, string value, int startIndex, int endIndex = 0, bool ignoreCase = false)
        {
            string textMain = text;

            string valueMain = value;

            if (startIndex < 0)
                return -1;
            return textMain.LastIndexOf(valueMain, startIndex, startIndex - endIndex + 1, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }

        public static int IndexOfFirstEx(this string text, IEnumerable<string> phrases, int startIndex = 0, bool ignoreCase = false, bool last = false)
        {
            return IndexOfFirstWhichEx(text, phrases, startIndex, ignoreCase, last).index;
        }

        public static (int index, string word) IndexOfFirstWhichEx(this string text, IEnumerable<string> phrases, int startIndex = 0, bool ignoreCase = false, bool last = false, bool matchWholeWord = false)
        {
            List<(int, string)> found = new List<(int, string)>();
            foreach (string phrase in phrases)
            {
                int foundIndex = -1;
                while ((foundIndex = !last ?
                    text.IndexOfEx(phrase, (foundIndex == -1 ? startIndex : foundIndex + 1), ignoreCase) :
                    //TODO przypadek startIndex == 0 nie musi oznaczać chęci szukania w całości
                    text.LastIndexOfEx(phrase, (foundIndex == -1 ? (startIndex == 0 ? text.Length : startIndex) : foundIndex - 1), ignoreCase)) != -1)
                {
                    if (!matchWholeWord || text.MatchesWholeWord(phrase, foundIndex))
                    {
                        found.Add((foundIndex, phrase));
                        break;
                    }
                }
            }
            return found.Count == 0 ? (-1, null) : (!last ? found.OrderBy(indexAndWord => indexAndWord.Item1) : found.OrderByDescending(indexAndWord => indexAndWord.Item1)).First();
        }

        public static int LastIndexOfFirstEx(this string text, IEnumerable<string> phrases, bool ignoreCase = false)
        {
            return text.IndexOfFirstEx(phrases, 0, ignoreCase, true);
        }

        public static (int index, string word) LastIndexOfFirstWhichEx(this string text, IEnumerable<string> phrases, bool ignoreCase = false)
        {
            return text.IndexOfFirstWhichEx(phrases, 0, ignoreCase, true);
        }

        public static bool ContainsEx(this string text, string value, bool ignoreCase = false, bool matchWholeWord = false)
        {
            return text.ContainsEx(value, out int position, ignoreCase, matchWholeWord);
        }

        public static bool ContainsEx(this string text, string value, out int position, bool ignoreCase = false, bool matchWholeWord = false)
        {
            if (!matchWholeWord)
            {
                position = text.IndexOfEx(value, ignoreCase);
                return position != -1;
            }
            else
            {
                int foundIndex = -1;
                while ((foundIndex = text.IndexOfEx(value, foundIndex + 1, ignoreCase)) != -1)
                {
                    if (text.MatchesWholeWord(value, foundIndex))
                    {
                        position = foundIndex;
                        return true;
                    }
                }
                position = -1;
                return false;
            }
        }

        public static bool CompareWholeWords(this string text, string phrase, bool ignoreCase = false)
        {
            return Equals(GetWholeWord(text), GetWholeWord(phrase), ignoreCase);
        }

        public static string GetWholeWord(this string text)
        {
            return text.Trim(separatorChars);
        }

        public static bool MatchesWholeWord(this string text, string phrase, int position)
        {
            return (position == 0 || text[position - 1].IsAny(separatorChars))
                && (position + phrase.Length == text.Length || text[position + phrase.Length].IsAny(separatorChars));
        }

        //TODO jak działa matchWholeWord? Używane w music
        public static bool EqualsSubstringAtEx(this string text, string phrase, int position, bool ignoreCase = false, bool matchWholeWord = false)
        {
            if (position >= 0)
            {
                if (position + phrase.Length > text.Length)
                    return false;
                return Equals(text.Substring(position, phrase.Length), phrase, ignoreCase)
                    && (!matchWholeWord || text.MatchesWholeWord(phrase, position));
            }
            else
            {
                if (text.Length + position - phrase.Length < -1)
                    return false;
                return Equals(text.Substring(text.Length + position - phrase.Length + 1, phrase.Length), phrase, ignoreCase)
                    && (!matchWholeWord || text.MatchesWholeWord(phrase, text.Length + position - phrase.Length + 1));
            }
        }

        public static bool EqualsSubstringAtEndEx(this string text, string phrase, bool ignoreCase = false)
        {
            return text.EqualsSubstringAtEx(phrase, -1, ignoreCase);
        }

        public static bool EqualsSubstringAtBeginningEx(this string text, string phrase, bool ignoreCase = false)
        {
            return text.EqualsSubstringAtEx(phrase, 0, ignoreCase);
        }

        public static bool EqualsAnySubstringAtEx(this string text, IEnumerable<string> phrases, int position, bool ignoreCase = false)
        {
            return text.EqualsAnySubstringAtWhichEx(phrases, position, out string which, ignoreCase);
        }

        public static bool EqualsAnySubstringAtWhichEx(this string text, IEnumerable<string> phrases, int position, out string which, bool ignoreCase = false, bool matchWholeWord = false)
        {
            foreach (string phrase in phrases)
                if (text.EqualsSubstringAtEx(phrase, position, ignoreCase, matchWholeWord))
                {
                    which = phrase;
                    return true;
                }
            which = null;
            return false;
        }

        public static bool EqualsAnyCharAtEx(this string text, IEnumerable<char> values, int position, out char which, bool ignoreCase = false)
        {
            foreach (char value in values)
                if (text.EqualsSubstringAtEx(value.ToString(), position, ignoreCase))
                {
                    which = value;
                    return true;
                }
            which = '\0';
            return false;
        }

        public static string ReplaceIfEqualsEx(this string text, string oldValue, string newValue, bool ignoreCase = false)
        {
            return Equals(text, oldValue, ignoreCase) ? newValue : text;
        }

        public static string SubstringFromToEx(this string text, int startIndex, int endIndex)
        {
            return text.Substring(startIndex, endIndex - startIndex);
        }

        //TODO ignoreCase i last zamienić kolejność
        public static string SubstringFromEx(this string text, string from, bool last = false, bool ignoreCase = false)
        {
            int fromPosition;
            if (!last)
                fromPosition = text.IndexOfEx(from, ignoreCase);
            else
                fromPosition = text.LastIndexOfEx(from, text.Length, ignoreCase);

            if (fromPosition == -1)
                fromPosition = -from.Length;

            return text.SubstringFromEx(fromPosition + from.Length);
        }

        public static string SubstringFromEx(this string text, int from)
        {
            if (from < 0)
                return text.Substring(text.Length + from);

            return text.Substring(from);
        }

        public static string SubstringFromEx(this string text, IEnumerable<string> from, bool ignoreCase = false, bool lastFrom = false)
        {
            (int fromPositionIndex, string fromValue) = text.IndexOfFirstWhichEx(from, 0, ignoreCase, lastFrom);
            if (fromPositionIndex == -1)
                return text;

            return text.SubstringFromEx(fromPositionIndex + fromValue.Length);
        }

        //TODO ignoreCase i last zamienić kolejność
        public static string SubstringToEx(this string text, string to, bool lastTo = false, bool ignoreCase = false)
        {
            int toPosition = !lastTo ? text.IndexOfEx(to, ignoreCase) : text.LastIndexOfEx(to, text.Length, ignoreCase);
            if (toPosition == -1)
                return text;
            return text.SubstringToEx(toPosition);
        }

        public static string SubstringToEx(this string text, int to)
        {
            int toPosition = to >= 0 ? to : text.Length + to;

            return text.Substring(0, toPosition);
        }

        public static string SubstringFromToEx(this string text, string from, string to, bool ignoreCase = false, bool lastFrom = false, bool lastTo = false, bool reverseSearching = false, bool includingSearched = false, int startIndex = 0, int endIndex = -1)
        {
            int fromPosition;
            int toPosition;

            if (!reverseSearching)
            {
                if (!lastFrom)
                    fromPosition = text.IndexOfEx(from, startIndex, endIndex, ignoreCase);
                else
                    fromPosition = text.LastIndexOfEx(from, (endIndex == -1 ? text.Length : endIndex), startIndex, ignoreCase);
                if (fromPosition == -1)
                    return text;

                if (!lastTo)
                    toPosition = text.IndexOfEx(to, fromPosition + (!includingSearched ? from.Length : 0), endIndex, ignoreCase);
                else
                    toPosition = text.LastIndexOfEx(to, (endIndex == -1 ? text.Length : endIndex), fromPosition + (!includingSearched ? from.Length : 0), ignoreCase);
                if (toPosition == -1)
                    return text;
            }
            else
            {
                if (!lastTo)
                    toPosition = text.IndexOfEx(to, startIndex, endIndex, ignoreCase);
                else
                    toPosition = text.LastIndexOfEx(to, (endIndex == -1 ? text.Length : endIndex), startIndex, ignoreCase);
                if (toPosition == -1)
                    return text;
                if (!includingSearched && toPosition == 0)
                    return text;

                if (!lastFrom)
                    fromPosition = text.IndexOfEx(from, 0, toPosition - 1 + (!includingSearched ? 0 : to.Length), ignoreCase);
                else
                    fromPosition = text.LastIndexOfEx(from, toPosition - 1 + (!includingSearched ? 0 : to.Length), 0, ignoreCase);
                if (fromPosition == -1)
                    return text;
            }

            return text.SubstringFromToEx(fromPosition + (!includingSearched ? from.Length : 0), toPosition + (!includingSearched ? 0 : to.Length));
        }

        public static string SubstringFromToEx(this string text, int startIndex, IEnumerable<string> to, bool ignoreCase = false, bool last = false)
        {
            int toPositionIndex = text.IndexOfFirstEx(to, startIndex, ignoreCase, last);
            if (toPositionIndex == -1)
                return text;

            if (startIndex <= toPositionIndex)
                return text.SubstringFromToEx(startIndex, toPositionIndex);
            else
                return text.SubstringFromToEx(toPositionIndex, startIndex);
        }

        //TODO reverseSearching
        public static string SubstringFromToEx(this string text, IEnumerable<string> from, IEnumerable<string> to, bool ignoreCase = false, bool lastFrom = false, bool lastTo = false)
        {
            (int fromPositionIndex, string fromValue) = text.IndexOfFirstWhichEx(from, 0, ignoreCase, lastFrom);
            if (fromPositionIndex == -1)
                return text;

            int toPositionIndex = text.IndexOfFirstEx(to, fromPositionIndex + fromValue.Length, ignoreCase, lastTo);
            if (toPositionIndex == -1)
                return text;

            return text.SubstringFromToEx(fromPositionIndex + fromValue.Length, toPositionIndex);
        }

        public static string RemoveFromToEx(this string text, string from, string to, bool last = false)
        {
            int fromPosition = !last ? text.IndexOf(from) : text.LastIndexOf(from);
            if (fromPosition == -1)
                return text;
            int toPosition = text.IndexOf(to, fromPosition);
            if (toPosition == -1)
                return text;
            return text.Remove(fromPosition, toPosition - fromPosition + to.Length);
        }

        public static bool Equals(string s1, string s2, bool ignoreCase = false)
        {
            return s1 != null ? s1.Equals(s2, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) : s2 == null;
        }

        public static IEnumerable<string> SplitIgnoreCaseEx(this string text, IEnumerable<string> separators, bool matchWholeWord = false)
        {
            (int index, string separator) indexAndSeparator;
            while ((indexAndSeparator = text.IndexOfFirstWhichEx(separators, 0, true, false, matchWholeWord)).index != -1)
            {
                yield return text.Substring(0, indexAndSeparator.index);
                text = text.Substring(indexAndSeparator.index + indexAndSeparator.separator.Length);
            }
            yield return text;
        }

        public static bool IsAllUpperEx(this string text)
        {
            for (int i = 0; i < text.Length; i++)
                if (Char.IsLetter(text[i]) && !Char.IsUpper(text[i]))
                    return false;

            return true;
        }

        public static string SetCharAtEx(this string text, int index, char character)
        {
            StringBuilder stringBuilder = new StringBuilder(text);
            stringBuilder[index] = character;
            return stringBuilder.ToString();
        }

        public static string ReplaceEx(this string text, string oldValue, string newValue, bool ignoreCase = false)
        {
            //TODO lista znaków specjalnych
            string oldValueMain = oldValue
                .Replace(@"\", @"\\")
                .Replace(@"$", @"\$");
            return Regex.Replace(text, oldValueMain, newValue, ignoreCase ? RegexOptions.IgnoreCase : RegexOptions.None);
        }

        public static string ReplaceAllToLowerEx(this string text, IEnumerable<string> phrases)
        {
            foreach (string phrase in phrases)
            {
                int position = text.IndexOf(phrase);
                if (position != -1)
                    text = text.Substring(0, position) + Char.ToLower(text[position]) + text.SubstringFromToEx(position + 1, text.Length);
            }
            return text;
        }

        public static string NormalizeEx(this string text)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
                result.Append(Normalize(text[i]));
            return result.ToString();
        }

        private static string Normalize(char letter)
        {
            bool lower = Char.IsLower(letter);
            char lowerLetter = lower ? letter : Char.ToLowerInvariant(letter);

            string resultLower = normalization.ContainsKey(lowerLetter) ? normalization[lowerLetter] : lowerLetter.ToString();

            return lower ? resultLower : resultLower.ToUpperInvariant();
        }

        public static string EscapeForHtmlEx(this string text)
        {
            //TODO część wspólna z NormalizeEx
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
                result.Append(EscapeForHtml(text[i]));
            return result.ToString();
        }

        private static string EscapeForHtml(char letter)
        {
            return htmlCharactersToEscape.Contains(letter) ? "\\" + letter : letter.ToString();
        }

        public static string NormalizeHtmlCharactersEx(this string text)
        {
            string result = text;

            foreach (KeyValuePair<char, string> normalizationData in htmlNormalizationForeignLetters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value)).Union(htmlSpecialNormalization.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value))).Union(htmlNormalizationCharacters.Select(vp => new KeyValuePair<char, string>(vp.Item2, vp.Item1))))
                text = text.ReplaceEx(normalizationData.Value, normalizationData.Key.ToString());

            return text;
        }

        public static string ConvertToHtmlEx(this string text, HtmlBodyUrl bodyUrl)
        {
            StringBuilder result = new StringBuilder();
            IEnumerable<KeyValuePair<char, string>> characters = htmlNormalizationForeignLetters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value)).Union(htmlNormalizationCharacters.Select(vp => new KeyValuePair<char, string>(vp.Item2, vp.Item1)));
            foreach (char c in text)
            {
                IEnumerable<KeyValuePair<char, string>> matchingCharacters = characters.Where(ch => ch.Key == c);
                if (matchingCharacters.Count() == 0)
                    result.Append(c);
                else if (matchingCharacters.Count() == 1)
                    result.Append(matchingCharacters.First().Value);
                else
                    result.Append(htmlNormalizationCharacters.Single(ch => ch.Item2 == c && ch.Item3 == bodyUrl).Item1);
            }
            return result.ToString();
        }

        public static string NormalizeUnicodeCharactersEx(this string text)
        {
            string result = text;
            foreach (KeyValuePair<char, string> normalizationData in unicodeNormalizationForeignLetters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value)).Union(unicodeNormalizationCharacters.Select(vp => new KeyValuePair<char, string>(vp.Value, vp.Key))))
                text = text.ReplaceEx(normalizationData.Value, normalizationData.Key.ToString(), true);

            return text;
        }

        public static string NormalizeUnicodeCCharactersEx(this string text)
        {
            string result = text;
            foreach (KeyValuePair<char, string> normalizationData in unicodeCNormalizationForeignLetters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value)).Union(unicodeCNormalizationCharacters.Select(vp => new KeyValuePair<char, string>(vp.Value, vp.Key))))
                text = text.ReplaceEx(normalizationData.Value, normalizationData.Key.ToString(), true);

            return text;
        }

        public static string NormalizeUnicodeUTF8CharactersEx(this string text)
        {
            string result = text;

            foreach (KeyValuePair<char, string> normalizationData in unicodeUTF8NormalizationForeignLetters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value)).Union(unicodeUTF8NormalizationCharacters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value))))
                text = text.ReplaceEx(normalizationData.Value, normalizationData.Key.ToString());

            return text;
        }

        //TODO wspólna część z ConvertToHtmlEx
        public static string ConvertToUnicodeUTF8Ex(this string text)
        {
            StringBuilder result = new StringBuilder();
            //TODO wspólna część z NormalizeUnicodeUTF8CharactersEx
            IEnumerable<KeyValuePair<char, string>> characters = unicodeUTF8NormalizationForeignLetters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value)).Union(unicodeUTF8NormalizationCharacters.Select(vp => new KeyValuePair<char, string>(vp.Key, vp.Value)));
            foreach (char c in text)
            {
                IEnumerable<KeyValuePair<char, string>> matchingCharacters = characters.Where(ch => ch.Key == c);
                if (matchingCharacters.Count() == 0)
                    result.Append(c);
                else if (matchingCharacters.Count() == 1)
                    result.Append(matchingCharacters.First().Value);
                else
                    throw new NotImplementedException();
            }
            return result.ToString();
        }

        public static string UTF8DecodeEx(this string text)
        {
            return Encoding.UTF8.GetString(Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding("Windows-1252"), Encoding.UTF8.GetBytes(text)));
        }

        public static string RemovePunctuations(this string text)
        {
            return new String(text.Where(c => !char.IsPunctuation(c)).ToArray());
        }

        public static bool IsCharSeparatorEx(this string text, int charPosition)
        {
            char character = text[charPosition];
            return Char.IsWhiteSpace(character) || Char.IsSeparator(character) || Char.IsPunctuation(character);
        }

        public static (int start, int end) GetDifferencePositions(string shorterText, string longerText)
        {
            int lengthDifference = longerText.Length - shorterText.Length;

            int differentPositionStart = -1;
            for (int i = 0; i < shorterText.Length; i++)
                if (shorterText[i] != longerText[i])
                {
                    differentPositionStart = i;
                    break;
                }
            int differentPositionEnd = -1;
            for (int i = shorterText.Length - 1; i >= 0; i--)
                if (shorterText[i] != longerText[i + lengthDifference])
                {
                    differentPositionEnd = i;
                    break;
                }

            return (differentPositionStart, differentPositionEnd);
        }

        private static string CuttedText(this string text, bool ignorePunctuations, bool ignorePolishLetters, bool trim)
        {
            string result = text;

            if (trim)
                result = result.Trim();
            if (ignorePunctuations)
                result = result.RemovePunctuations();
            if (ignorePolishLetters)
                result = result.NormalizeEx();

            return result;
        }

        private static void ProcessPhrases<T>(string text, IEnumerable<string> phrases, Func<string, string, T> findMatch, Func<T, bool> isMatch, Func<bool, bool> matchedPhrase, Action<string, T> foundPhraseAction, bool breakAfterFirstMatch, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false)
        {
            string textMain = text.CuttedText(ignorePunctuations, ignorePolishLetters, trim);

            foreach (string phrase in phrases)
            {
                string phraseMain = phrase.CuttedText(ignorePunctuations, ignorePolishLetters, trim);

                T foundStruct = findMatch(textMain, phraseMain);
                bool found = isMatch(foundStruct);
                if (matchedPhrase(found))
                {
                    foundPhraseAction(phrase, foundStruct);
                    if (breakAfterFirstMatch)
                        break;
                }
            }
        }

        private static void ProcessPhrasesEquals(string text, IEnumerable<string> phrases, Func<bool, bool> matchedPhrase, Action<string> foundPhraseAction, bool breakAfterFirstMatch, bool ignoreCase = false, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false)
        {
            ProcessPhrases<bool>(text, phrases,
                (string textMain, string phraseMain) => { return Equals(textMain, phraseMain, ignoreCase); },
                (bool equals) => { return equals; },
                matchedPhrase,
                (string phrase, bool equals) => { foundPhraseAction(phrase); },
                breakAfterFirstMatch, ignorePunctuations, ignorePolishLetters, trim);
        }

        private static void ProcessPhrasesContains(string text, IEnumerable<string> phrases, Func<bool, bool> matchedPhrase, Action<string, IEnumerable<int>> foundPhraseAction, bool breakAfterFirstMatch, bool includeDuplicates, bool ignoreCase = false, bool ignorePunctuations = false, bool ignorePolishLetters = false, bool trim = false, bool matchWholeWord = false)
        {
            ProcessPhrases<(bool, IEnumerable<int>)>(text, phrases,
                (string textMain, string phraseMain) =>
                {
                    if (!includeDuplicates)
                    {
                        bool contains = textMain.ContainsEx(phraseMain, out int foundIndex, ignoreCase, matchWholeWord);
                        return (contains, new int[] { foundIndex });
                    }
                    else
                    {
                        IEnumerable<int> positions = textMain.IndexesOfEx(phraseMain, ignoreCase, matchWholeWord);
                        return (positions.Any(), positions);
                    }
                },
                ((bool contains, IEnumerable<int> foundIndexes) found) => { return found.contains; },
                matchedPhrase,
                (string phrase, (bool contains, IEnumerable<int> foundIndexes) found) => { foundPhraseAction(phrase, found.foundIndexes); },
                breakAfterFirstMatch, ignorePunctuations, ignorePolishLetters, trim);
        }
    }
}
