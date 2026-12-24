using System;
using System.Globalization;
using System.Linq;
using System.Text;
using CircassianCalendar;
using CircassianCalendar.Events;

namespace Circassian_Calender_Console
{
    internal class Program
    {
        private static readonly EventManager _eventManager = new();
        private static readonly CircassianCultureDate _cultureDate = new();
        private static readonly CircassianDateFormatter _dateFormatter = new();

        private static CircassianDialect _activeDialect = CircassianDialect.Eastern;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            SeedSampleEvents();

            bool keepRunning = true;

            while (keepRunning)
            {
                PrintTodayBanner();
                PrintMainMenu();

                int choice = ReadIntInRange("Select an option (1-13): ", 1, 13);

                Console.WriteLine();
                ExecuteChoice(choice);

                Console.WriteLine();
                keepRunning = AskContinueOrExit();
                Console.Clear();
            }

            Console.WriteLine("Test runner closed cleanly. Good luck, Abu jabagh!");
        }

        private static void PrintTodayBanner()
        {
            DateTime today = DateTime.Today;
            var calc = new CircassianDateCalculator(today);
            var crs = calc.GetDate();

            string dayName = _cultureDate.GetDayName(today.DayOfWeek, _activeDialect);
            string monthName = _cultureDate.GetMonthName(crs.Month, _activeDialect);

            string hijriText;
            try
            {
                string[] hijriMonths =
                 {
                 "Muharram", "Safar", "Rabi al-Awwal", "Rabi al-Thani",
                 "Jumada al-Ula", "Jumada al-Akhirah", "Rajab", "Shaban",
                 "Ramadan", "Shawwal", "Dhu al-Qadah", "Dhu al-Hijjah"
                 };
                var h = calc.GetHijriDate();
                hijriText = $"{h} | Month: {hijriMonths[h.Month - 1]} | Day: {today.DayOfWeek}";
            }
            catch (Exception ex)
            {
                hijriText = $"N/A ({ex.Message})";
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=================================================================");
            Console.WriteLine($"             TODAY'S DATES (Dialect: {_activeDialect})                 ");
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine($"  Gregorian  : {today:yyyy/MM/dd} | Month: {today.ToString("MMMM", CultureInfo.InvariantCulture)} | Day: {today.DayOfWeek}");
            Console.WriteLine($"  Circassian : {crs} | Month: {monthName} | Day: {dayName}");
            Console.WriteLine($"  Hijri      : {hijriText}");
            Console.WriteLine("=================================================================");
            Console.ResetColor();
        }

        private static void PrintMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================================");
            Console.WriteLine("       Circassian Calendar & EventManager Test Runner (CLI)     ");
            Console.WriteLine("=================================================================");
            Console.ResetColor();

            Console.WriteLine("1. Date conversion lab (Gregorian <-> Circassian + Hijri)");
            Console.WriteLine("2. Circassian month start & end bounds");
            Console.WriteLine("3. Time navigation lab (days / months / years / hours / minutes)");
            Console.WriteLine("4. Browse all Circassian occasions (Formatted)");
            Console.WriteLine("5. Browse Circassian days & months (Eastern & Western dialects)");
            Console.WriteLine("6. Switch active Circassian dialect (Eastern / Western)");
            Console.WriteLine("7. Add a new event (RepeatFrequency, reminder & details)");
            Console.WriteLine("8. List all stored events");
            Console.WriteLine("9. Search events by title");
            Console.WriteLine("10. Search events by Gregorian date");
            Console.WriteLine("11. Search events by Circassian date");
            Console.WriteLine("12. Edit or remove an event (EditEvent / RemoveEvent)");
            Console.WriteLine("13. Run all automatic tests");
            Console.WriteLine("-----------------------------------------------------------------");
        }

        private static void ExecuteChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    ShowConversionLab();
                    break;
                case 2:
                    ShowMonthBoundsLab();
                    break;
                case 3:
                    ShowNavigationLab();
                    break;
                case 4:
                    ShowAllCircassianOccasions();
                    break;
                case 5:
                    ShowCircassianDaysAndMonths();
                    break;
                case 6:
                    SwitchDialectInteractive();
                    break;
                case 7:
                    AddEventInteractive();
                    break;
                case 8:
                    ListAllEvents();
                    break;
                case 9:
                    SearchByTitleInteractive();
                    break;
                case 10:
                    SearchByGregorianInteractive();
                    break;
                case 11:
                    SearchByCircassianInteractive();
                    break;
                case 12:
                    EditOrRemoveEventMenu();
                    break;
                case 13:
                    SelfTests.RunAll();
                    break;
            }
        }

        #region 1-6: Calendar, Navigation, Occasions & Culture
        private static void ShowConversionLab()
        {
            Console.WriteLine("--- [1] Date Conversion Lab ---");
            Console.WriteLine("1. Gregorian date -> Circassian & Hijri");
            Console.WriteLine("2. Circassian date -> Gregorian");

            int mode = ReadIntInRange("Select conversion mode (1 or 2): ", 1, 2);

            if (mode == 1)
            {
                DateTime gregDate = ReadDate("Enter Gregorian date (yyyy/MM/dd): ");
                var calc = new CircassianDateCalculator(gregDate);
                var crsDate = calc.GetDate();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Gregorian Date  : {gregDate:yyyy/MM/dd} ({gregDate.DayOfWeek} / {_cultureDate.GetDayName(gregDate.DayOfWeek, _activeDialect)})");
                Console.WriteLine($"Circassian Date : {crsDate} ({_cultureDate.GetMonthName(crsDate.Month, _activeDialect)})");
                Console.WriteLine($"Day of Year     : {calc.CircassianDayOfYear()}");

                try
                {
                    Console.WriteLine($"Hijri (UmAlQura): {calc.GetHijriDate()}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Hijri (UmAlQura): N/A ({ex.Message})");
                }
                Console.ResetColor();
            }
            else
            {
                int year = ReadIntInRange("Enter Circassian year (e.g. 4217): ", 1, 9999);
                int month = ReadIntInRange("Enter Circassian month (1 to 12): ", 1, 12);
                int day = ReadIntInRange("Enter Circassian day (1 to 31): ", 1, 31);

                try
                {
                    var calc = new CircassianDateCalculator();
                    DateTime gregDate = calc.ToGregorianDate(year, month, day);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Circassian Input : {year}/{month:D2}/{day:D2} ({_cultureDate.GetMonthName(month, _activeDialect)})");
                    Console.WriteLine($"Gregorian Result : {gregDate:yyyy/MM/dd} ({gregDate.DayOfWeek} / {_cultureDate.GetDayName(gregDate.DayOfWeek, _activeDialect)})");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    PrintError($"Conversion failed: {ex.Message}");
                }
            }
        }

        private static void ShowMonthBoundsLab()
        {
            Console.WriteLine("--- [2] Circassian Month Start & End Bounds ---");
            DateTime date = ReadDate("Enter Gregorian date (yyyy/MM/dd): ");

            try
            {
                var calc = new CircassianDateCalculator(date);
                var crs = calc.GetDate();
                DateTime start = calc.GetCircassianMonthStart(date);
                DateTime end = calc.GetCircassianMonthEnd(date);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Target Date       : {date:yyyy/MM/dd} ({crs} - {_cultureDate.GetMonthName(crs.Month, _activeDialect)})");
                Console.WriteLine($"Month Start (Greg): {start:yyyy/MM/dd}");
                Console.WriteLine($"Month End (Greg)  : {end:yyyy/MM/dd}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                PrintError($"Failed to compute month bounds: {ex.Message}");
            }
        }

        private static void ShowNavigationLab()
        {
            Console.WriteLine("--- [3] Circassian Time Navigation Lab ---");
            DateTime baseDate = ReadDate("Enter base Gregorian date (yyyy/MM/dd): ");

            Console.WriteLine("Select navigation unit:");
            Console.WriteLine("1. AddCircassianDays");
            Console.WriteLine("2. AddCircassianMonths");
            Console.WriteLine("3. AddCircassianYears");
            Console.WriteLine("4. AddCircassianHours");
            Console.WriteLine("5. AddCircassianMinutes");

            int unit = ReadIntInRange("Select unit (1-5): ", 1, 5);
            int amount = ReadIntInRange("Enter amount (positive or negative, e.g. 10 or -5): ", -100000, 100000);

            try
            {
                var calc = new CircassianDateCalculator(baseDate);
                DateTime result = unit switch
                {
                    1 => calc.AddCircassianDays(baseDate, amount),
                    2 => calc.AddCircassianMonths(baseDate, amount),
                    3 => calc.AddCircassianYears(baseDate, amount),
                    4 => calc.AddCircassianHours(baseDate, amount),
                    5 => calc.AddCircassianMinutes(baseDate, amount),
                    _ => baseDate
                };

                var afterCalc = new CircassianDateCalculator(result);
                var beforeCrs = calc.GetDate();
                var afterCrs = afterCalc.GetDate();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Before : {baseDate:yyyy/MM/dd HH:mm} | {beforeCrs} ({_cultureDate.GetMonthName(beforeCrs.Month, _activeDialect)})");
                Console.WriteLine($"After  : {result:yyyy/MM/dd HH:mm} | {afterCrs} ({_cultureDate.GetMonthName(afterCrs.Month, _activeDialect)})");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                PrintError($"Navigation failed: {ex.Message}");
            }
        }

        private static void ShowAllCircassianOccasions()
        {
            Console.WriteLine("--- [4] All Circassian Occasions ---");

            int gregYear = ReadIntInRange("Enter Gregorian year to format occasions (e.g. 2026): ", 1900, 9999);

            Console.WriteLine("Select dialect:");
            Console.WriteLine("1. Eastern");
            Console.WriteLine("2. Western");
            int dialectChoice = ReadIntInRange("Select dialect (1 or 2): ", 1, 2);
            CircassianDialect dialect = dialectChoice == 1 ? CircassianDialect.Eastern : CircassianDialect.Western;

            Console.WriteLine("Select display format:");
            Console.WriteLine("1. CircassianOnly");
            Console.WriteLine("2. CircassianGregorian");
            Console.WriteLine("3. CircassianHijri");
            int fmtChoice = ReadIntInRange("Select format (1-3): ", 1, 3);

            DateDisplayFormat format = fmtChoice switch
            {
                1 => DateDisplayFormat.CircassianOnly,
                2 => DateDisplayFormat.CircassianGregorian,
                3 => DateDisplayFormat.CircassianHijri,
                _ => DateDisplayFormat.CircassianGregorian
            };

            Console.WriteLine("=================================================================");
            int index = 1;
            foreach (var occasion in CircassianOccasionRepository.DefaultOccasion)
            {
                try
                {
                    string formatted = _dateFormatter.FormatOccasion(occasion, gregYear, dialect, format);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"{index++:D2}. ");
                    Console.ResetColor();
                    Console.WriteLine(formatted);
                }
                catch (Exception ex)
                {
                    PrintError($"Occasion #{index++} error: {ex.Message}");
                }
            }
        }

        private static void ShowCircassianDaysAndMonths()
        {
            Console.WriteLine("--- [5] Circassian Days & Months (Eastern & Western) ---");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[Weekdays - Eastern vs Western]");
            Console.ResetColor();
            foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
            {
                string eastDay = _cultureDate.GetDayName(day, CircassianDialect.Eastern);
                string westDay = _cultureDate.GetDayName(day, CircassianDialect.Western);
                Console.WriteLine($"  {day,-10} | Eastern: {eastDay,-14} | Western: {westDay}");
            }

            Console.WriteLine("-----------------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[Months 1..12 - Eastern vs Western]");
            Console.ResetColor();
            for (int m = 1; m <= 12; m++)
            {
                string eastMonth = _cultureDate.GetMonthName(m, CircassianDialect.Eastern);
                string westMonth = _cultureDate.GetMonthName(m, CircassianDialect.Western);
                Console.WriteLine($"  Month {m:D2}   | Eastern: {eastMonth,-16} | Western: {westMonth}");
            }
        }

        private static void SwitchDialectInteractive()
        {
            Console.WriteLine("--- [6] Switch Active Dialect ---");
            Console.WriteLine("1. Eastern");
            Console.WriteLine("2. Western");

            int choice = ReadIntInRange("Select dialect (1 or 2): ", 1, 2);
            _activeDialect = choice == 1 ? CircassianDialect.Eastern : CircassianDialect.Western;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Active dialect is now: {_activeDialect}");
            Console.ResetColor();
        }
        #endregion

        #region 7-12: EventManager CRUD & Search
        private static void AddEventInteractive()
        {
            Console.WriteLine("--- [7] Add New Event ---");

            string title = ReadNonEmptyString("Enter event title: ");
            DateTime startDate = ReadDate("Enter start date (yyyy/MM/dd): ");

            DateTime endDate;
            while (true)
            {
                endDate = ReadDate("Enter end date (yyyy/MM/dd): ");
                if (endDate < startDate)
                {
                    PrintError("End date cannot be earlier than start date!");
                    continue;
                }
                break;
            }

            RepeatFrequency repeat = ReadRepeatFrequency();

            Console.WriteLine("Set a reminder time before event start?");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");
            int remChoice = ReadIntInRange("Select option (1 or 2): ", 1, 2);

            DateTime? reminderTime = null;
            if (remChoice == 1)
            {
                DateTime remDate = ReadDate("Enter reminder date (yyyy/MM/dd): ");
                reminderTime = remDate.Date;
            }

            Console.Write("Enter location name (optional, Enter to skip): ");
            string location = (Console.ReadLine() ?? string.Empty).Trim();

            Console.Write("Enter description (optional, Enter to skip): ");
            string description = (Console.ReadLine() ?? string.Empty).Trim();

            try
            {
                var newEvent = new CalendarEvent(title, startDate, endDate, repeat,
                    locationName: location, description: description);

                if (reminderTime.HasValue)
                {
                    newEvent.ReminderTime = reminderTime.Value;
                }

                _eventManager.AddEvent(newEvent);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Event added successfully!");
                PrintEventDetails(newEvent);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                PrintError($"Failed to add event: {ex.Message}");
            }
        }

        private static void ListAllEvents()
        {
            Console.WriteLine("--- [8] All Stored Events ---");

            if (_eventManager.Events.Count == 0)
            {
                PrintError("No events are currently stored.");
                return;
            }

            for (int i = 0; i < _eventManager.Events.Count; i++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[{i + 1}]");
                Console.ResetColor();
                PrintEventDetails(_eventManager.Events[i]);
                Console.WriteLine("---------------------------------");
            }
        }

        private static void SearchByTitleInteractive()
        {
            Console.WriteLine("--- [9] Search Events by Title ---");
            Console.Write("Enter title or keyword: ");
            string title = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(title))
            {
                PrintError("Search title cannot be empty!");
                return;
            }

            string result = _eventManager.SearchByTitle(title);
            PrintSearchResult(result);
        }

        private static void SearchByGregorianInteractive()
        {
            Console.WriteLine("--- [10] Search Events by Gregorian Date ---");
            DateTime date = ReadDate("Enter Gregorian date (yyyy/MM/dd): ");

            string result = _eventManager.SearchByGregorianDate(date);
            PrintSearchResult(result);
        }

        private static void SearchByCircassianInteractive()
        {
            Console.WriteLine("--- [11] Search Events by Circassian Date ---");
            int year = ReadIntInRange("Enter Circassian year (e.g. 4217): ", 1, 9999);
            int month = ReadIntInRange("Enter Circassian month (1 to 12): ", 1, 12);
            int day = ReadIntInRange("Enter Circassian day (1 to 31): ", 1, 31);

            string result = _eventManager.SearchByCircassianDate(year, month, day);
            PrintSearchResult(result);
        }

        private static void EditOrRemoveEventMenu()
        {
            Console.WriteLine("--- [12] Edit or Remove Existing Event ---");
            Console.WriteLine("1. Edit event (EditEvent)");
            Console.WriteLine("2. Remove event (RemoveEvent)");

            int action = ReadIntInRange("Select action (1 or 2): ", 1, 2);

            if (action == 1)
                EditEventInteractive();
            else
                RemoveEventInteractive();
        }

        private static void EditEventInteractive()
        {
            if (_eventManager.Events.Count == 0)
            {
                PrintError("No events available to edit.");
                return;
            }

            ListAllEvents();
            int index = ReadIntInRange($"Select event number to edit (1 to {_eventManager.Events.Count}): ", 1, _eventManager.Events.Count) - 1;
            CalendarEvent oldEvent = _eventManager.Events[index];

            string newTitle = ReadNonEmptyString($"New title (current: {oldEvent.Title}): ");
            DateTime newStart = ReadDate($"New start date (current: {oldEvent.StartDate:yyyy/MM/dd}): ");

            DateTime newEnd;
            while (true)
            {
                newEnd = ReadDate($"New end date (current: {oldEvent.EndDate:yyyy/MM/dd}): ");
                if (newEnd < newStart)
                {
                    PrintError("End date cannot be earlier than start date!");
                    continue;
                }
                break;
            }

            RepeatFrequency newRepeat = ReadRepeatFrequency();

            Console.Write($"New location (current: {oldEvent.LocationName}): ");
            string newLocation = (Console.ReadLine() ?? string.Empty).Trim();

            Console.Write($"New description (current: {oldEvent.Description}): ");
            string newDesc = (Console.ReadLine() ?? string.Empty).Trim();

            try
            {
                var updatedEvent = new CalendarEvent(newTitle, newStart, newEnd, newRepeat,
                    locationName: newLocation, description: newDesc);

                string status = _eventManager.EditEvent(oldEvent, updatedEvent);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(status);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                PrintError($"Failed to edit event: {ex.Message}");
            }
        }

        private static void RemoveEventInteractive()
        {
            if (_eventManager.Events.Count == 0)
            {
                PrintError("No events available to remove.");
                return;
            }

            ListAllEvents();
            int index = ReadIntInRange($"Select event number to remove (1 to {_eventManager.Events.Count}): ", 1, _eventManager.Events.Count) - 1;
            CalendarEvent target = _eventManager.Events[index];

            bool removed = _eventManager.RemoveEvent(target);
            if (removed)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Event \"{target.Title}\" removed successfully.");
                Console.ResetColor();
            }
            else
            {
                PrintError("Event could not be removed.");
            }
        }
        #endregion

        #region Validation, Formatting & Loop Helpers
        private static RepeatFrequency ReadRepeatFrequency()
        {
            Console.WriteLine("Select RepeatFrequency:");
            Console.WriteLine("1. Daily");
            Console.WriteLine("2. Weekly");
            Console.WriteLine("3. Monthly");
            Console.WriteLine("4. Yearly");

            int choice = ReadIntInRange("Select option (1-4): ", 1, 4);

            return choice switch
            {
                1 => RepeatFrequency.Daily,
                2 => RepeatFrequency.Weekly,
                3 => RepeatFrequency.Monthly,
                4 => RepeatFrequency.Yearly,
                _ => RepeatFrequency.Daily
            };
        }

        private static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                PrintError($"Invalid input! Enter a whole number between {min} and {max}.");
            }
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }

                PrintError("Input cannot be empty! Please enter a valid value.");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            string[] formats = { "yyyy/MM/dd", "yyyy-MM-dd", "yyyy/M/d", "yyyy-M-d" };

            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(input) &&
                    DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                {
                    return parsed.Date;
                }

                PrintError("Invalid date! Use yyyy/MM/dd (e.g. 2026/03/23).");
            }
        }

        private static bool AskContinueOrExit()
        {
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine("Do you want to continue or exit?");
            Console.WriteLine("1. Continue");
            Console.WriteLine("0. Exit");

            int choice = ReadIntInRange("Enter choice (1 = Continue, 0 = Exit): ", 0, 1);
            return choice == 1;
        }

        private static void PrintSearchResult(string result)
        {
            if (result.StartsWith("No ", StringComparison.OrdinalIgnoreCase) ||
                result.StartsWith("Invalid ", StringComparison.OrdinalIgnoreCase) ||
                result.StartsWith("Please ", StringComparison.OrdinalIgnoreCase))
            {
                PrintError(result);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Search Results:");
                Console.WriteLine(result);
                Console.ResetColor();
            }
        }

        private static void PrintEventDetails(CalendarEvent ev)
        {
            var calcStart = new CircassianDateCalculator(ev.StartDate);
            var crsStart = calcStart.GetDate();
            Console.WriteLine($"Title        : {ev.Title}");
            Console.WriteLine($"Start Date   : {ev.StartDate:yyyy/MM/dd} ({crsStart} - {_cultureDate.GetMonthName(crsStart.Month, _activeDialect)})");
            Console.WriteLine($"End Date     : {ev.EndDate:yyyy/MM/dd}");
            Console.WriteLine($"Repeat       : {ev.RepeatFrequency}");

            if (ev.ReminderTime.HasValue)
                Console.WriteLine($"ReminderTime : {ev.ReminderTime.Value:yyyy/MM/dd}");

            if (!string.IsNullOrWhiteSpace(ev.LocationName))
                Console.WriteLine($"Location     : {ev.LocationName}");

            if (!string.IsNullOrWhiteSpace(ev.Description))
                Console.WriteLine($"Description  : {ev.Description}");
        }

        private static void PrintError(string message)
        {
            try
            {
                Console.Beep();
            }
            catch
            {
                // Ignore if console beep is unsupported
            }

            ConsoleColor prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ForegroundColor = prev;
        }

        private static void SeedSampleEvents()
        {
            try
            {
                _eventManager.AddEvent(new CalendarEvent("Circassian New Year",
                    new DateTime(2026, 3, 21), new DateTime(2026, 3, 21), RepeatFrequency.Yearly,
                    locationName: "Main Hall", description: "Circassian calendar new year observance"));

                _eventManager.AddEvent(new CalendarEvent("Cultural Study Session",
                    new DateTime(2026, 12, 12), new DateTime(2026, 12, 12), RepeatFrequency.Weekly,
                    locationName: "Community Hall", description: "Weekly calendar & heritage session"));
            }
            catch
            {
                // Ignore sample errors during startup
            }
        }
        #endregion
    }
}