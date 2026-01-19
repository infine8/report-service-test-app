using System.ComponentModel.DataAnnotations;

namespace ReportService.Application;

public static class Guards
{
    public static void ValidateYearMonth(int year, int month)
    {
        if (year < 2000 || year > DateTime.Now.Year)
        {
            throw new ValidationException("Year must be between 2000 and the current year");
        }

        if (month < 1 || month > 12)
        {
            throw new ValidationException("Month must be between 1 and 12");
        }
    }

    public static void ValidateInn(string inn)
    {
        if (string.IsNullOrWhiteSpace(inn))
        {
            throw new ValidationException("INN cannot be null or empty");
        }

        if (!inn.All(char.IsDigit))
        {
            throw new ValidationException("INN must contain only digits");
        }
    }

    public static void ValidateBuhCode(string buhCode)
    {
        if (string.IsNullOrWhiteSpace(buhCode))
        {
            throw new ValidationException("BuhCode cannot be null or empty");
        }
    }
}