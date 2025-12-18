using LetterFrequencyService.Models;

namespace LetterFrequencyService
{
    public static class LetterFrequencyUtilities
    {
        public static List<LetterStat> GetLetterFrequencies(string textToAnalyze)
        {
            var list = new List<LetterStat>();
            var letterCountDictionary = GetLetterCounts(textToAnalyze);
            int totalLetters = letterCountDictionary.Values.Sum();
            var orderedLetterCountDictionary = letterCountDictionary.OrderBy(kvp => kvp.Key);

            foreach (var kvp in orderedLetterCountDictionary)
            {
                list.Add(new LetterStat {
                    Letter = kvp.Key,
                    Count = kvp.Value,
                    Percent = (int)((double)kvp.Value / totalLetters * 100)
                });
            }

            return list;
        }

        public static Dictionary<char, int> GetLetterCounts(string textToAnalyze)
        {
            var letterCountDictionary = new Dictionary<char, int>();

            foreach (char c in textToAnalyze)
            {
                var normalizedLetter = TextUtilities.NormalizeLetter(c);

                if (!TextUtilities.IsEnglishAsciiUppercase(normalizedLetter)) continue;

                letterCountDictionary[normalizedLetter] = letterCountDictionary.GetValueOrDefault(normalizedLetter) + 1;
            }

            return letterCountDictionary;
        }
    }
}
