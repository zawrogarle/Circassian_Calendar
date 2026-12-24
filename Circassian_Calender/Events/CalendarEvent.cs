using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianCalendar
{
    public class CalendarEvent
    {
        #region Fields
        private DateTime? _reminderTime;
        #endregion

        #region Properties
        public string Title { get; private set; } = string.Empty;
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public TimeZoneInfo TimeZoneInfo { get; set; } = TimeZoneInfo.Local;
        public RepeatFrequency? RepeatFrequency { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        #endregion

        #region Constructors
        public CalendarEvent(string title,DateTime startDate, DateTime endDate, RepeatFrequency? repeatFrequency = null,
            TimeZoneInfo? timeZoneInfo = null, string locationName = "",
            string description = "")
        {            
            this.Title = ValidateTitle(title);

            if (endDate < startDate)
                throw new ArgumentException("End date cannot be before beginning date!");

            this.StartDate = startDate;
            this.EndDate = endDate;
            this.RepeatFrequency = repeatFrequency;
            this.TimeZoneInfo = timeZoneInfo ?? TimeZoneInfo.Local;
            this.LocationName = locationName;
            this.Description = description;
        }
        #endregion
        
        #region Validations
        //Title
        private static string ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty!");
           return title.Trim(); 
        }

        //Reminder
        public DateTime? ReminderTime
        { get => _reminderTime;
            set
            {
                if (value.HasValue && value.Value >= StartDate)
                {
                    throw new ArgumentException("Reminder cannot be after the event!");
                }
                _reminderTime = value;
            }
        }
        public bool OccursOn(DateTime date)
        {
            var target = date.Date;
            if(target <  StartDate.Date) return false;
            if (RepeatFrequency is null) return target <= EndDate.Date;

            int duration = (EndDate.Date - StartDate.Date).Days;
            for (int i = 0; ; i++)
            {
                var start = RepeatFrequency switch
                {
                    CircassianCalendar.RepeatFrequency.Daily => StartDate.Date.AddDays(i),
                    CircassianCalendar.RepeatFrequency.Weekly => StartDate.Date.AddDays(7 * i),
                    CircassianCalendar.RepeatFrequency.Monthly => StartDate.Date.AddMonths(i),
                    _=> StartDate.Date.AddYears(i)
                };
                if(start > target) return false;
                if(target <= start.AddDays(duration)) return true;
            }
        }
        public void SetSchedule(DateTime startDate, DateTime endDate, DateTime? reminderTime = null)
        {
            if (endDate < startDate)
            { throw new ArgumentException("The end date of the event cannot be before beginning!"); }
            if (reminderTime.HasValue && reminderTime.Value >= startDate)
            {
                throw new ArgumentException("Reminder cannot be after or at start of event!");
            }
            if (reminderTime.HasValue && reminderTime.Value < DateTime.Now)
            {
                throw new ArgumentException("Reminder cannot be in the past!");
            }
            this.StartDate = startDate;
            this.EndDate = endDate;
            this._reminderTime = reminderTime;
        }
        #endregion
    }
}
