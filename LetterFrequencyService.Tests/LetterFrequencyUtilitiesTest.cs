using LetterFrequencyService.Models;
using Xunit;

namespace LetterFrequencyService.Tests
{
    public class LetterFrequencyUtilitiesTest
    {
        [Fact]
        public void GetLetterCounts_Should_Return_An_Empty_Dictionary_On_EmptyString()
        {
            var emptyLetterCountDictionary = new Dictionary<char, int>();
            var result = LetterFrequencyUtilities.GetLetterCounts("");
            Assert.Equal(emptyLetterCountDictionary, result);
        }

        [Fact]
        public void GetLetterCounts_Should_Return_An_Empty_Dictionary_When_No_Letters_Are_Present()
        {
            var emptyLetterCountDictionary = new Dictionary<char, int>();
            var result = LetterFrequencyUtilities.GetLetterCounts("1@ßæÆ🤔");
            Assert.Equal(emptyLetterCountDictionary, result);
        }

        [Fact]
        public void GetLetterCounts_Should_Count_e_E_And_Accented_Es_As_The_Same()
        {
            const string variousECharacters = "eEéÉèÈëËêÊ";
            var letterCountDictionary = new Dictionary<char, int>
            {
                { 'E', variousECharacters.Length }
            };
            var result = LetterFrequencyUtilities.GetLetterCounts(variousECharacters);
            Assert.Equal(letterCountDictionary, result);
        }

        [Fact]
        public void GetLetterCounts_Should_Count_n_N_ñ_and_Ñ_As_The_Same()
        {
            const string variousNCharacters = "ÑñnN";
            var letterCountDictionary = new Dictionary<char, int>
            {
                { 'N', variousNCharacters.Length }
            };
            var result = LetterFrequencyUtilities.GetLetterCounts(variousNCharacters);
            Assert.Equal(letterCountDictionary, result);
        }

        [Fact]
        public void GetLetterCounts_Should_Not_Count_Ligatures()
        {
            const string variousLigatures = "æœÆŒßẞ";
            var emptyLetterCountDictionary = new Dictionary<char, int>();
            var result = LetterFrequencyUtilities.GetLetterCounts(variousLigatures);
            Assert.Equal(emptyLetterCountDictionary, result);
        }

        [Fact]
        public void GetLetterCounts_Should_Treat_Lowercase_And_Uppercase_As_The_Same_Letter()
        {
            const string lowerAndUppercaseLetters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var result = LetterFrequencyUtilities.GetLetterCounts(lowerAndUppercaseLetters);
            var total = result.Values.Sum();

            Assert.Equal(26, result.Keys.Count());
            Assert.True(result.Values.All(v => v == 2));
        }

        [Theory]
        [InlineData("")]
        [InlineData("123")]
        [InlineData("æÆ")]
        [InlineData("🤔")]
        [InlineData("\r\n\t")]
        public void GetLetterFrequencies_Should_Return_An_Empty_List_If_There_Are_No_Appropriate_Letters(string textToTest)
        {
            var emptyLetterStatsList = new List<LetterStat>();
            var result = LetterFrequencyUtilities.GetLetterFrequencies(textToTest);
            Assert.Equal(emptyLetterStatsList, result);
        }

        [Theory]
        [InlineData("🤔Aäa\tBbCcÇçEe0éÉÈë1Ææ")]
        public void GetLetterFrequencies_Should_Show_Valid_Percentages_Only_For_Valid_Letters(string textToTest)
        {
            var letterStatsList = new List<LetterStat>
            {
                new LetterStat() { Letter = 'A', Count =  3, Percent =  20 },
                new LetterStat() { Letter = 'B', Count =  2, Percent =  13 },
                new LetterStat() { Letter = 'C', Count =  4, Percent =  26 },
                new LetterStat() { Letter = 'E', Count =  6, Percent =  40 },
            };

            var result = LetterFrequencyUtilities.GetLetterFrequencies(textToTest);
            Assert.Equal(letterStatsList.Where(l => l.Letter == 'A').Select(l => l.Percent), result.Where(l => l.Letter == 'A').Select(l => l.Percent));
            Assert.Equal(letterStatsList.Where(l => l.Letter == 'B').Select(l => l.Percent), result.Where(l => l.Letter == 'B').Select(l => l.Percent));
            Assert.Equal(letterStatsList.Where(l => l.Letter == 'C').Select(l => l.Percent), result.Where(l => l.Letter == 'C').Select(l => l.Percent));
            Assert.Equal(letterStatsList.Where(l => l.Letter == 'E').Select(l => l.Percent), result.Where(l => l.Letter == 'E').Select(l => l.Percent));
        }
    }
}
