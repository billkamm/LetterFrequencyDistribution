using System.Globalization;
using System.Text;

namespace LetterFrequencyService
{
    public static class TextUtilities
    {
        public static char NormalizeLetter(char c)
        {
            // This will prevent multi-byte characters such as emojis from causing an exception in the Normalize method
            // If we wish to handle these we would have convert the string into Rune types instead of Char types
            if (char.IsSurrogate(c)) { return c; }

            string s = c.ToString().Normalize(NormalizationForm.FormD);

            foreach (char ch in s)
            {
                if (Char.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                {
                    return char.ToUpperInvariant(ch);
                }
            }

            return c;
        }

        public static bool IsEnglishAsciiUppercase(char c)
        {
            return c >= 'A' && c <= 'Z';
        }
    }
}
