namespace MauiComponents;

using System.Globalization;

internal static class PromptFilter
{
    public static bool CanReplace(string text, int start, int length, string replacement, PromptParameter parameter)
    {
        if (replacement.Length == 0)
        {
            return true;
        }

        if (start + length > text.Length)
        {
            return false;
        }

        var value = text.Remove(start, length).Insert(start, replacement);
        return ((parameter.MaxLength <= 0) || (value.Length <= parameter.MaxLength)) &&
               ((parameter.PromptType == PromptType.Default) || IsNumber(value, parameter.PromptType == PromptType.Decimal, parameter.Sign));
    }

    private static bool IsNumber(string value, bool isDecimal, bool sign)
    {
        var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        var hasSeparator = false;
        for (var i = 0; i < value.Length; i++)
        {
            var c = value[i];
            if (Char.IsAsciiDigit(c) || (sign && (i == 0) && (c is '-' or '+')))
            {
                continue;
            }

            if (!isDecimal || hasSeparator || ((c != '.') && !separator.Contains(c, StringComparison.Ordinal)))
            {
                return false;
            }

            hasSeparator = true;
        }

        return true;
    }
}
