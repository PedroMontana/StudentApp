using System;
using System.Globalization;

public static class DateHelper
{
    public static bool TryParseUSDate(string input, out DateTime date)
    {
        return DateTime.TryParseExact(
            input,
            "MM/dd/yyyy",
            CultureInfo.GetCultureInfo("en-US"),
            DateTimeStyles.None,
            out date);
    }

    public static bool TryParseEuropeanDate(string input, out DateTime date)
    {
        return DateTime.TryParseExact(
            input,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date);
    }

    // more flexible
    public static bool TryParseDate(string input, string format, string cultureName, out DateTime date)
    {
        return DateTime.TryParseExact(
            input,
            format,
            CultureInfo.GetCultureInfo(cultureName),
            DateTimeStyles.None,
            out date);
    }
}