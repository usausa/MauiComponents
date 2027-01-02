namespace MauiComponents.Tests;

using System.Globalization;

public sealed class PromptFilterTests
{
    [Theory]
    [InlineData(PromptType.Default, true, "a-.", true)]
    [InlineData(PromptType.Number, true, "-12", true)]
    [InlineData(PromptType.Number, true, "+12", true)]
    [InlineData(PromptType.Number, false, "12", true)]
    [InlineData(PromptType.Number, false, "-12", false)]
    [InlineData(PromptType.Number, true, "1.2", false)]
    [InlineData(PromptType.Number, true, "1-2", false)]
    [InlineData(PromptType.Number, true, "12a", false)]
    [InlineData(PromptType.Decimal, true, "-1.2", true)]
    [InlineData(PromptType.Decimal, false, "1.2", true)]
    [InlineData(PromptType.Decimal, false, "-1.2", false)]
    [InlineData(PromptType.Decimal, true, "1.2.3", false)]
    [InlineData(PromptType.Decimal, true, "1,2", false)]
    [InlineData(PromptType.Decimal, true, "12a", false)]
    public void InputIsLimitedByType(PromptType type, bool sign, string value, bool expected)
    {
        var parameter = new PromptParameter { PromptType = type, Sign = sign };

        Assert.Equal(expected, CanReplace("en-US", string.Empty, 0, 0, value, parameter));
    }

    [Theory]
    [InlineData("1,2", true)]
    [InlineData("1.2", true)]
    [InlineData("1.2,3", false)]
    public void DecimalAcceptsSeparatorOfCulture(string value, bool expected)
    {
        var parameter = new PromptParameter { PromptType = PromptType.Decimal };

        Assert.Equal(expected, CanReplace("de-DE", string.Empty, 0, 0, value, parameter));
    }

    [Theory]
    [InlineData("12", 0, 0, "-", true)]
    [InlineData("12", 1, 0, "-", false)]
    [InlineData("-12", 0, 0, "1", false)]
    [InlineData("-12", 0, 1, "1", true)]
    public void ReplacementIsCheckedAtPosition(string text, int start, int length, string replacement, bool expected)
    {
        var parameter = new PromptParameter { PromptType = PromptType.Number };

        Assert.Equal(expected, CanReplace("en-US", text, start, length, replacement, parameter));
    }

    [Theory]
    [InlineData("123", 3, 0, "4", false)]
    [InlineData("123", 2, 1, "4", true)]
    [InlineData("12", 2, 0, "3", true)]
    [InlineData("12345", 4, 1, "", true)]
    public void MaxLengthLimitsResult(string text, int start, int length, string replacement, bool expected)
    {
        var parameter = new PromptParameter { MaxLength = 3 };

        Assert.Equal(expected, CanReplace("en-US", text, start, length, replacement, parameter));
    }

    [Fact]
    public void InvalidTextCanBeDeleted()
    {
        var parameter = new PromptParameter { PromptType = PromptType.Number };

        Assert.True(CanReplace("en-US", "abc", 2, 1, string.Empty, parameter));
    }

    [Fact]
    public void RangeOutsideOfTextIsRejected()
    {
        Assert.False(CanReplace("en-US", "12", 1, 5, "3", new PromptParameter()));
    }

    [Theory]
    [InlineData("123", "1234", "1234")]
    [InlineData("123", "12345a", "123")]
    [InlineData("123", "123456", "123")]
    [InlineData("123", "12\uFF14", "123")]
    [InlineData("abc", "ab", "ab")]
    [InlineData("11", "1", "1")]
    [InlineData("123", "", "")]
    public void InvalidNumberIsReverted(string previous, string text, string expected)
    {
        var parameter = new PromptParameter { PromptType = PromptType.Number, MaxLength = 5 };

        Assert.Equal(expected, PromptFilter.Correct(previous, text, parameter));
    }

    [Theory]
    [InlineData("", "\u3042\u3044\u3046\u3048", "\u3042\u3044\u3046")]
    [InlineData("ab", "a123b", "a1b")]
    [InlineData("abc", "abcd", "abc")]
    [InlineData("abcde", "abcde", "abcde")]
    [InlineData("abcde", "abcd", "abcd")]
    [InlineData("abcde", "abcdef", "abcde")]
    [InlineData("ab", "ab\uD83D\uDE00", "ab")]
    public void ExceededTextIsTruncated(string previous, string text, string expected)
    {
        var parameter = new PromptParameter { MaxLength = 3 };

        Assert.Equal(expected, PromptFilter.Correct(previous, text, parameter));
    }

    private static bool CanReplace(string culture, string text, int start, int length, string replacement, PromptParameter parameter)
    {
        var current = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        try
        {
            return PromptFilter.CanReplace(text, start, length, replacement, parameter);
        }
        finally
        {
            CultureInfo.CurrentCulture = current;
        }
    }
}
