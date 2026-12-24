using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace CircassianCalendar
{
    public class CircassianDateCalculator
    {
        #region Fields
        private const int StartDay = 21;
        private const int StartMonth = 3;
        private const int YearOffset = 4209;
        private readonly DateTime _date;
        #endregion

        #region Constructors
        public CircassianDateCalculator() : this(DateTime.Today) { }
        public CircassianDateCalculator(DateTime date)
        {
            _date = date.Date;
        }
        #endregion

        #region Calculate Circassian Date yyyy/MM/dd
        public int CircassianYear()
        {
            //CrsYearBgn : Circassian Year Beginning
            var crsYearBgn = new DateTime(_date.Year, StartMonth, StartDay);
            if (_date.Date < crsYearBgn)
                return _date.Year - 1 + YearOffset;
            return _date.Year + YearOffset;
        }
        public int CircassianDayOfYear()
        {
            DateTime startDate = _date < new DateTime(_date.Year, StartMonth, StartDay)
                ? new DateTime(_date.Year - 1, StartMonth, StartDay)
                : new DateTime(_date.Year, StartMonth, StartDay);

            int dayOfCrsYear = (_date - startDate).Days + 1;
            return dayOfCrsYear;
        }
        public int CircassianMonth()
        {
            int anchorMonth = _date.Day < StartDay ? (_date.Month == 1 ? 12 : _date.Month - 1) : _date.Month;
            int crsMonth = anchorMonth - StartMonth + 1;
            if (crsMonth <= 0)
            {
                crsMonth += 12;
            }
            return crsMonth;
        }
        public int CircassianDayOfMonth()
        {
            int anchorMonth = _date.Day < StartDay ? (_date.Month == 1 ? 12 : _date.Month - 1) : _date.Month;
            int anchorYear = (_date.Month == 1 && _date.Day < StartDay) ? _date.Year - 1 : _date.Year;
            DateTime monthStart = new(anchorYear, anchorMonth, StartDay);
            return (_date - monthStart).Days + 1;
        }
        #endregion

        #region Return Circassian date format
        public record CircassianDate(int Year, int Month, int Day)
        {
            public override string ToString() => $"{Year}/{Month:D2}/{Day:D2}";
        }
        public CircassianDate GetDate()
        {
            return new CircassianDate(CircassianYear(), CircassianMonth(), CircassianDayOfMonth());
        }
        #endregion

        #region Return Hijri date format
        public record HijriDate(int Year, int Month, int Day)
        {
            public override string ToString() => $"{Year}/{Month:D2}/{Day:D2}";
        }
        public HijriDate GetHijriDate()
        {
            Calendar hijrical = new UmAlQuraCalendar();
            if (_date < hijrical.MinSupportedDateTime || _date > hijrical.MaxSupportedDateTime)
                throw new ArgumentException("Invalid date!");
            int year = hijrical.GetYear(_date);
            int month = hijrical.GetMonth(_date);
            int day = hijrical.GetDayOfMonth(_date);
            return new HijriDate(year, month, day);
        }
        #endregion

        #region Convert Circassian date → Gregorian date "For Display"
        public DateTime ToGregorianDate(int CircassianYear, int CircassianMonth, int CircassianDay)
        {
            int startGregYear = CircassianYear - YearOffset;
            var yearStart = new DateTime(startGregYear, StartMonth, StartDay);
            for (int offset = 0; offset < 370; offset++)
            {
                var candidate = yearStart.AddDays(offset);
                var crs = new CircassianDateCalculator(candidate).GetDate();

                if (crs.Year == CircassianYear && crs.Month == CircassianMonth && crs.Day == CircassianDay)
                {
                    return candidate;
                }
            }
            throw new ArgumentException("Invalid Circassian Date!");
        }

        public DateTime GetCircassianMonthStart(DateTime date)
        {
            var target = new CircassianDateCalculator(date).GetDate();
            var cursor = date.Date;

            while (cursor > DateTime.MinValue.AddDays(1))
            {
                var prevDate = cursor.AddDays(-1);
                var prev = new CircassianDateCalculator(prevDate).GetDate();
                if (prev.Year != target.Year || prev.Month != target.Month)
                    break;
                cursor = prevDate;
            }
            return cursor;
        }
        public DateTime GetCircassianMonthEnd(DateTime date)
        {
            var target = new CircassianDateCalculator(date).GetDate();
            var cursor = date.Date;

            while (cursor < DateTime.MaxValue.AddDays(-1))
            {
                var nextDate = cursor.AddDays(1);
                var next = new CircassianDateCalculator(nextDate).GetDate();
                if (next.Year != target.Year || next.Month != target.Month)
                    break;
                cursor = nextDate;
            }
            return cursor;
        }
        #endregion

        #region Circassian Date Functions
        public DateTime AddCircassianDays(DateTime date, int days)
        {
            return date.AddDays(days);
        }
        public DateTime AddCircassianMonths(DateTime date, int months)
        {
            var current = new CircassianDateCalculator(date).GetDate();
            int totalMonths = (current.Year * 12 + (current.Month - 1)) + months;

            int newYear = totalMonths / 12;
            int newMonth = (totalMonths % 12) + 1;

            if (newMonth <= 0)
            {
                newMonth += 12;
                newYear -= 1;
            }
            int targetDay = current.Day;
            while (targetDay > 0)
            {
                try
                {
                    return ToGregorianDate(newYear, newMonth, targetDay).Add(date.TimeOfDay);
                }
                catch (ArgumentException)
                {
                    targetDay--;
                }
            }
            throw new ArgumentException("Unable to calculate target Circassian date!");
        }
        public DateTime AddCircassianYears(DateTime date, int years)
        {
            var current = new CircassianDateCalculator(date).GetDate();

            int newYear = current.Year + years;
            int targetMonth = current.Month;

            int targetDay = current.Day;
            while (targetDay > 0)
            {
                try
                {
                    return ToGregorianDate(newYear, targetMonth, targetDay).Add(date.TimeOfDay);
                }
                catch (ArgumentException)
                {
                    targetDay--;
                }
            }
            throw new ArgumentException("Unable to calculate target Circassian date!");
        }
        public DateTime AddCircassianHours(DateTime date, int hours)
        {
            return date.AddHours(hours);
        }
        public DateTime AddCircassianMinutes(DateTime date, int minutes)
        {
            return date.AddMinutes(minutes);
        }
        #endregion
    }
}