using Xunit;

namespace LetterFrequencyService.Tests
{
    public class TextUtilitiesTest
    {
        [Fact]
        public void NormalizeLetter_Should_Return_LowercaseLetters_As_Uppercase()
        {
            var result = TextUtilities.NormalizeLetter('a');

            Assert.Equal('A', result);
        }

        [Fact]
        public void NormalizeLetter_Should_Return_UppercaseLetters_As_Uppercase()
        {
            var result = TextUtilities.NormalizeLetter('A');

            Assert.Equal('A', result);
        }

        [Fact]

        public void NormalizeLetter_Should_Return_Basic_NonLetterCharacters_As_Is()
        {
            const char tab = '\t';
            const char nullTerminator = '\0';
            var numberResult = TextUtilities.NormalizeLetter('1');
            var controlCharacterResult = TextUtilities.NormalizeLetter(tab);
            var nullTerminatorResult = TextUtilities.NormalizeLetter(nullTerminator);

            Assert.Equal('1', numberResult);
            Assert.Equal(tab, controlCharacterResult);
            Assert.Equal(nullTerminator, nullTerminatorResult);
        }

        [Fact]

        public void NormalizeLetter_Should_Return_Just_The_Letter_From_Combined_Characters()
        {
            const char cafeE = 'é';
            const char jalapenoN = 'ñ';
            var jalapenoNResult = TextUtilities.NormalizeLetter(jalapenoN);
            var cafeEResult = TextUtilities.NormalizeLetter(cafeE);

            Assert.Equal('N', jalapenoNResult);
            Assert.Equal('E', cafeEResult);
        }

        [Fact]

        public void NormalizeLetter_Should_Return_NonCombined_Foreign_Letters_As_Is_Or_Uppercase()
        {
            const char sz = 'ß';
            const char ae = 'æ';
            var szResult = TextUtilities.NormalizeLetter(sz);
            var aeResult = TextUtilities.NormalizeLetter(ae);

            Assert.Equal(sz, szResult);  // There is an uppercase version of this letter as of a year or two ago. .Net out-of-date on this.
                                         // If this breaks in the future trying adding ẞ to the expected
            Assert.Equal('Æ', aeResult); // This is ok that it uppercases this letter
        }

        [Fact]

        public void NormalizeLetter_Should_Return_EachSurrogateAsIs_From_MultiByte_Characters()
        {
            const string emoji = "🤔";

            foreach (char c in emoji)
            {
                Assert.Equal(c, TextUtilities.NormalizeLetter(c));
            }
        }

        [Theory]
        [InlineData('A', true)]
        [InlineData('a', false)]
        [InlineData('1', false)]
        [InlineData('é', false)]
        [InlineData('É', false)]
        [InlineData('Æ', false)]
        [InlineData('\t', false)]
        public void IsEnglishAsciiUppercase_Should_ReturnTrue_For_A_to_Z_And_False_For_Everything_Else(char c, bool isUppercase)
        {
            Assert.Equal(TextUtilities.IsEnglishAsciiUppercase(c), isUppercase);
        }
    }
}
