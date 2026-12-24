using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace CircassianCalendar.Events
{
    public class EventManager
    {
        #region Fields
        private readonly List<CalendarEvent> _events = [];
        #endregion

        #region Properties
        public IReadOnlyList<CalendarEvent> Events => _events.AsReadOnly();
        #endregion

        #region Add & Remove & Edit
        public void AddEvent(CalendarEvent calendarEvent)
        {
            if (calendarEvent is null)
                throw new ArgumentNullException(nameof(calendarEvent),"Event cannot be empty!");
            _events.Add(calendarEvent);
        }

        public bool RemoveEvent(CalendarEvent calendarEvent) 
        {
            if (calendarEvent is null)
                return false;
            return _events.Remove(calendarEvent);
        }

        public string EditEvent(CalendarEvent oldEvent, CalendarEvent editedEvent)
        {
            if (oldEvent is null || editedEvent is null)
                return "Event can't be empty!";
            int index = _events.IndexOf(oldEvent);
            if (index < 0)
                return "Event not found!";

            _events[index] = editedEvent;
            return "Event updated successfully";
        }
        #endregion

        #region Search
        public string SearchByTitle (string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return "Please enter a valid 'Event Title' to search!";

            string Keyword = title.Trim();
            var matches = _events.Where(e => 
            !string.IsNullOrWhiteSpace(e.Title) &&
            e.Title.Contains(Keyword, StringComparison.OrdinalIgnoreCase)).ToList();   
            if (matches.Count == 0) return "No event found with this name!";

            return string.Join(Environment.NewLine,matches.Select(e =>
            $" {e.Title} : ({e.StartDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)})"));
        }

        public string SearchByGregorianDate (DateTime date)
        {
            DateTime targetDate = date.Date;

            var matches = _events.Where(e =>
            e.OccursOn(date) && e.StartDate.Date <= targetDate && e.EndDate.Date >= targetDate).ToList();

            if (matches.Count == 0) return "No event found on this date!";

            return string.Join(Environment.NewLine, matches.Select(e =>
            $"{e.Title} ({e.StartDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)} to {e.EndDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)})"));
        }

        public string SearchByCircassianDate(int circassianYear, int circassianMonth, int circassianDay)
        {
            try
            {
                var calculator = new CircassianDateCalculator();
                DateTime gregorianDate = calculator.ToGregorianDate(circassianYear,circassianMonth,circassianDay);
                return SearchByGregorianDate(gregorianDate);
            }
            catch (ArgumentException)
            {
                return "Invalid circassian date!";
            }
        }
        #endregion
    }
}