using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace CircassianCalendar
{
    public class CircassianDateFormatter
    {
        public string FormatOccasion(CircassianOccasion occasion, int gregorianYear, CircassianDialect dialect, DateDisplayFormat format)
        {
            var gregDate = new DateTime(gregorianYear, occasion.Month, occasion.Day);
            var calculator = new CircassianDateCalculator(gregDate);
            var crsDate = new CircassianDateCalculator(gregDate).GetDate();
            string title = occasion.GetName(dialect);
            return format switch
            {
                DateDisplayFormat.CircassianOnly => $"{title} - Адг : {crsDate} гъэ",
                DateDisplayFormat.CircassianGregorian => $"{title} - Адг : {crsDate} гъэ | Хьиса : {gregDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)} гъэ",
                DateDisplayFormat.CircassianHijri => $"{title} - Адг : {crsDate} гъэ | Хьиджрэ : {calculator.GetHijriDate()} гъэ",
                _ => $"{title} - {crsDate}"
            };
        }
    }
}
