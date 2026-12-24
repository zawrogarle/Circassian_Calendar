using System;
using System.Globalization;
using System.Linq;
using CircassianCalendar;
using CircassianCalendar.Events;

namespace Circassian_Calender_Console
{
    internal static class SelfTests
    {
        private static int _passed;
        private static int _failed;

        public static void RunAll()
        {
            _passed = 0;
            _failed = 0;

            Run("Dates", TestDates);
            Run("Month names", TestMonthNames);
            Run("Add functions", TestAdd);
            Run("Occasions", TestOccasions);
            Run("Validation", TestValidation);
            Run("Repeat", TestRepeat);
            Run("EventManager", TestManager);
            Run("Culture format", TestCulture);

            Console.WriteLine($"\nPassed: {_passed} | Failed: {_failed}");
        }

        private static void Run(string name, Action test)
        {
            Console.WriteLine($"--- {name} ---");
            try { test(); }
            catch (Exception ex) { Check($"{name} crashed: {ex.Message}", false); }
        }

        private static void Check(string name, bool ok)
        {
            if (ok) _passed++; else _failed++;
            Console.ForegroundColor = ok ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"{(ok ? "PASS" : "FAIL")} : {name}");
            Console.ResetColor();
        }

        private static void Equal<T>(string name, T expected, T actual) =>
            Check($"{name} (expected {expected}, got {actual})", Equals(expected, actual));

        private static void Throws(string name, Action action)
        {
            try { action(); Check(name, false); }
            catch (ArgumentException) { Check(name, true); }
        }

        private static DateTime D(int y, int m, int d) => new(y, m, d);

        private static string Crs(DateTime date) =>
            new CircassianDateCalculator(date).GetDate().ToString();

        private static CalendarEvent Event(DateTime start, RepeatFrequency? repeat = null) =>
            new("Test Event", start, start, repeat);

        private static void TestDates()
        {
            Equal("New year", "6236/01/01", Crs(D(2027, 3, 21)));
            Equal("Last day of year", "6235/12/28", Crs(D(2027, 3, 20)));
            Equal("December", "6235/10/05", Crs(D(2026, 12, 25)));
            Equal("January", "6235/10/16", Crs(D(2027, 1, 5)));

            var calc = new CircassianDateCalculator(D(2026, 12, 25));
            Equal("Month start", D(2026, 12, 21), calc.GetCircassianMonthStart(D(2026, 12, 25)));
            Equal("Month end", D(2027, 1, 20), calc.GetCircassianMonthEnd(D(2026, 12, 25)));

            int errors = 0;
            for (var day = D(2026, 1, 1); day <= D(2028, 12, 31); day = day.AddDays(1))
            {
                try
                {
                    var c = new CircassianDateCalculator(day).GetDate();
                    if (calc.ToGregorianDate(c.Year, c.Month, c.Day) != day) errors++;
                }
                catch (ArgumentException) { errors++; }
            }
            Equal("Round trip errors 2026-2028", 0, errors);
            Throws("Invalid Circassian date", () => calc.ToGregorianDate(6235, 12, 31));
        }

        private static void TestMonthNames()
        {
            var culture = new CircassianCultureDate();
            Equal("Month 1", "Гъатхэпэ", culture.GetMonthName(1, CircassianDialect.Eastern));
            Equal("Month 10", "Дыгъэгъазэ", culture.GetMonthName(10, CircassianDialect.Eastern));
            Equal("Month 12", "Мазае", culture.GetMonthName(12, CircassianDialect.Eastern));
            Throws("Month 13 rejected", () => culture.GetMonthName(13, CircassianDialect.Eastern));
        }

        private static void TestAdd()
        {
            var date = new DateTime(2026, 12, 25, 14, 30, 0);
            var calc = new CircassianDateCalculator(date);
            Equal("Add days", date.AddDays(1), calc.AddCircassianDays(date, 1));
            Equal("Add hours", date.AddHours(1), calc.AddCircassianHours(date, 1));
            Equal("Add minutes", date.AddMinutes(15), calc.AddCircassianMinutes(date, 15));
            Equal("Add months", date.AddMonths(1), calc.AddCircassianMonths(date, 1));
            Equal("Add years", date.AddYears(1), calc.AddCircassianYears(date, 1));
        }

        private static void TestOccasions()
        {
            var repo = new CircassianOccasionRepository();
            int Count(DateTime d) => repo.GetOccasionsForDate(d).Count();

            Equal("New year 21 March", 1, Count(D(2027, 3, 21)));
            Equal("Women's day 23 June", 1, Count(D(2027, 6, 23)));
            Equal("Nothing on 21 June", 0, Count(D(2027, 6, 21)));
            Equal("Harvest 2026", 1, Count(D(2026, 9, 24)));
            Equal("Harvest 2027", 1, Count(D(2027, 9, 30)));
        }

        private static void TestValidation()
        {
            var start = D(2030, 5, 10);
            Throws("Empty title", () => new CalendarEvent("  ", start, start, null));
            Throws("End before start", () => new CalendarEvent("A", start, start.AddDays(-1), null));
            Throws("SetSchedule end before start", () => Event(start).SetSchedule(start, start.AddDays(-1)));
            Throws("Reminder after start", () => Event(start).ReminderTime = start.AddDays(1));
            Throws("Reminder in the past", () => Event(start).SetSchedule(start, start, D(2000, 1, 1)));
        }

        private static void TestRepeat()
        {
            var start = D(2027, 1, 31);

            Check("No repeat: same day", Event(start).OccursOn(start));
            Check("No repeat: next day", !Event(start).OccursOn(start.AddDays(1)));
            Check("Daily", Event(start, RepeatFrequency.Daily).OccursOn(start.AddDays(3)));
            Check("Weekly", Event(start, RepeatFrequency.Weekly).OccursOn(start.AddDays(7)));
            Check("Weekly: day 8", !Event(start, RepeatFrequency.Weekly).OccursOn(start.AddDays(8)));
            Check("Monthly end of month", Event(start, RepeatFrequency.Monthly).OccursOn(D(2027, 2, 28)));
            Check("Monthly back to 31", Event(start, RepeatFrequency.Monthly).OccursOn(D(2027, 3, 31)));
            Check("Yearly", Event(start, RepeatFrequency.Yearly).OccursOn(D(2028, 1, 31)));
            Check("Before start", !Event(start, RepeatFrequency.Daily).OccursOn(start.AddDays(-1)));
        }

        private static void TestManager()
        {
            var manager = new EventManager();
            var first = Event(D(2027, 1, 5));
            manager.AddEvent(first);

            Check("Search title", manager.SearchByTitle("test").Contains("Test Event"));
            Check("Search Gregorian", manager.SearchByGregorianDate(D(2027, 1, 5)).Contains("Test Event"));
            Check("Search Circassian", manager.SearchByCircassianDate(6235, 10, 16).Contains("Test Event"));

            var second = new CalendarEvent("Edited", D(2027, 1, 6), D(2027, 1, 6), null);
            manager.EditEvent(first, second);
            Equal("Edit", "Edited", manager.Events[0].Title);
            Check("Remove", manager.RemoveEvent(second));
            Equal("Count after remove", 0, manager.Events.Count);
        }

        private static void TestCulture()
        {
            var old = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ar-SA");

                var newYear = CircassianOccasionRepository.DefaultOccasion.First(o => o.Month == 3 && o.Day == 21);
                string text = new CircassianDateFormatter().FormatOccasion(
                    newYear, 2027, CircassianDialect.Eastern, DateDisplayFormat.CircassianGregorian);
                Check("Formatter stays Gregorian", text.Contains("2027/03/21"));

                var manager = new EventManager();
                manager.AddEvent(Event(D(2027, 1, 5)));
                Check("Title search format", manager.SearchByTitle("Test").Contains("2027/01/05"));
                Check("Date search format", manager.SearchByGregorianDate(D(2027, 1, 5)).Contains("2027/01/05"));
            }
            finally
            {
                CultureInfo.CurrentCulture = old;
            }
        }
    }
}