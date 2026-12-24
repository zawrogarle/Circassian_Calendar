namespace CircassianCalendar
{
    public class CircassianOccasionRepository
    {
        public static readonly List<CircassianOccasion> DefaultOccasion =
        [
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 3, Day: 14,EasternName: "Адыгэ тхыбзэм и махуэ",       WesternName: "Адыгэ тхыбзэм и маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 3, Day: 21,EasternName: "Адыгэ илъсыщlэ",              WesternName: "Адыгэ илъэсыкl"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 4, Day: 25,EasternName: "Адыгэ ныпым и махуэ",         WesternName: "Адыгэ быракъым и маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 5, Day: 21,EasternName: "Щыгъуэ махуэ",                WesternName: "Шъыгъо маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 6, Day: 23,EasternName: "Адыгэ бзылъхугъэ и махуэ",    WesternName: "Адыгэ бзылъфыгъэм и маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 8, Day: 1 ,EasternName: "Хэкум къэзыгъэзэжахэм я махуэ",WesternName: "Хэкум Къэзыгъэзэжьыгъэхэм я маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 9, Day: 18,EasternName: "Адыгэ кхъуей и махуэ",        WesternName: "адыгэ къуае и маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 9, Day: 20,EasternName: "Адыгэ махуэ",                 WesternName: "Адыгэ маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 9, Day: 26,EasternName: "Тхьэшхуэгухьэж",              WesternName: "Тхьэшхогухьэж"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 9, Day: 28,EasternName: "Адыгэ фащэм и махуэ",         WesternName: "Адыгэ шъуашэм и маф"),
            new CircassianOccasion (OccasionCalendarType.Gregorian,Month: 12,Day: 22,EasternName: "Дыгъэгъазэ",                  WesternName: "Тыгъэгъаз"),
        ];
        private static int HarvestDay(int year)
        {
            var d = new DateTime(year, 9, 24);
            while(d.DayOfWeek != DayOfWeek.Thursday) d = d.AddDays(1);
            return d.Day;
        }
        public IEnumerable<CircassianOccasion> GetOccasionsForDate(DateTime date)=>
            DefaultOccasion
            .Select(o => o.EasternName == "Тхьэшхуэгухьэж" ? o with { Day = HarvestDay(date.Year) } : o)
            .Where(o => o.Month == date.Month && o.Day == date.Day);
    }
}
