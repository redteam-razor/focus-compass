namespace FocusCompass.Components;

public static class Dates
{
    // Reid lives in South Africa (UTC+2, no DST).
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(2));

    public static string Short(DateOnly d) => d.ToString("d MMM");
    public static string Long(DateOnly d) => d.ToString("dddd, d MMMM yyyy");

    public static string Relative(DateOnly d)
    {
        var days = d.DayNumber - Today.DayNumber;
        return days switch
        {
            0 => "today",
            1 => "tomorrow",
            -1 => "yesterday",
            < 0 => $"{-days} days ago",
            < 14 => $"in {days} days",
            < 60 => $"in {days / 7} weeks",
            _ => $"in {days / 30} months"
        };
    }
}
