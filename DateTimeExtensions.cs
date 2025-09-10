using System.Globalization;

public static class DateTimeExtensions
{
    public static string ToTurkishDate(this DateTime date)
    {
        return date.ToString("dd MMMM yyyy", new CultureInfo("tr-TR"));
    }

    public static string ToReadableRange(this DateTime start, DateTime end)
    {
        return $"{start:dd.MM.yyyy} - {end:dd.MM.yyyy}";
    }

    public static int TotalWeekdays(this DateTime start, DateTime end)
    {
        int days = 0;
        for (var date = start; date <= end; date = date.AddDays(1))
        {
            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                days++;
        }
        return days;
    }
}
