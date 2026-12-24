namespace CircassianCalendar
{
    public enum OccasionCalendarType
    {
        Circassian,
        Gregorian,
        Hijri
    }

    public record CircassianOccasion(OccasionCalendarType CalendarType, int Month, int Day, string EasternName, string WesternName)
    {
        public string GetName(CircassianDialect dialect) => dialect switch { CircassianDialect.Eastern => EasternName, CircassianDialect.Western => WesternName, _ => EasternName };
    }
}
