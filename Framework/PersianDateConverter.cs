using System.Globalization;

namespace Framework;

public static class PersianDateConverter
{
    public static string ToPersianDate(this DateOnly date)
    {
        var pc = new PersianCalendar();
        int year = pc.GetYear(date.ToDateTime(TimeOnly.MinValue));
        int month = pc.GetMonth(date.ToDateTime(TimeOnly.MinValue));
        int day = pc.GetDayOfMonth(date.ToDateTime(TimeOnly.MinValue));
        return $"{year:0000}/{month:00}/{day:00}";
    }
}
