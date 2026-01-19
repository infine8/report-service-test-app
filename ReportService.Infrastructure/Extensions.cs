using System.Globalization;

namespace ReportService.Infrastructure;

public static class Extensions
{
    public static string FormatToEurCurrency(this decimal amount)
    {
        var euroFormat = new CultureInfo("en-US")
        {
            NumberFormat =
            {
                CurrencySymbol = "€",
                CurrencyDecimalSeparator = ".",
                CurrencyGroupSeparator = ","
            }
        };

        return amount.ToString("C", euroFormat);
    }
}