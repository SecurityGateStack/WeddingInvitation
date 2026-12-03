using System.Globalization;
using System.Text;

namespace WeddingInvitation.Components.Invitation;

public static class PersianDigits
{
    private static readonly char[] Digits = "۰۱۲۳۴۵۶۷۸۹".ToCharArray();

    public static string Format(int value, int minWidth = 1)
    {
        var s = value.ToString(CultureInfo.InvariantCulture).PadLeft(minWidth, '0');
        var sb = new StringBuilder(s.Length);
        foreach (var c in s)
        {
            sb.Append(char.IsAsciiDigit(c) ? Digits[c - '0'] : c);
        }
        return sb.ToString();
    }
}