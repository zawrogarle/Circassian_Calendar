using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianCalendar
{
    public class CircassianCultureDate
    {
        #region Circassian day names
        public string GetDayName(DayOfWeek day, CircassianDialect dialect) => (dialect, day) switch
        {
            (CircassianDialect.Eastern, DayOfWeek.Sunday) => "Тхьэмахуэ",
            (CircassianDialect.Western, DayOfWeek.Sunday) => "Тхьаумаф",

            (CircassianDialect.Eastern, DayOfWeek.Monday) => "Блыщхьэ",
            (CircassianDialect.Western, DayOfWeek.Monday) => "Блыпэ",

            (CircassianDialect.Eastern, DayOfWeek.Tuesday) => "Гъубж",
            (CircassianDialect.Western, DayOfWeek.Tuesday) => "Гъубдж",

            (CircassianDialect.Eastern, DayOfWeek.Wednesday) => "Бэрэжъей",
            (CircassianDialect.Western, DayOfWeek.Wednesday) => "Бэрэскэжъый",

            (CircassianDialect.Eastern, DayOfWeek.Thursday) => "Мэхуэку",
            (CircassianDialect.Western, DayOfWeek.Thursday) => "Мэфэку",

            (CircassianDialect.Eastern, DayOfWeek.Friday) => "Мэрейм",
            (CircassianDialect.Western, DayOfWeek.Friday) => "Бэрэскэшху",

            (CircassianDialect.Eastern, DayOfWeek.Saturday) => "Щэбэт",
            (CircassianDialect.Western, DayOfWeek.Saturday) => "Шэмбэт",
            _=> day.ToString()

        };
        #endregion

        #region Circassian month names 
        public string GetMonthName(int circassianMonth, CircassianDialect dialect)
        {
            if (circassianMonth < 1 || circassianMonth > 12)
                throw new ArgumentOutOfRangeException(nameof(circassianMonth));
            int nameIndex = (circassianMonth + 1) % 12 + 1;
            return (dialect, nameIndex) switch
           {
               (CircassianDialect.Eastern, 1) => "Щӏыщылэ",
               (CircassianDialect.Western, 1) => "Щылэ",

               (CircassianDialect.Eastern, 2) => "Мазае",
               (CircassianDialect.Western, 2) => "Мэзай",

               (CircassianDialect.Eastern, 3) => "Гъатхэпэ",
               (CircassianDialect.Western, 3) => "Гъэтхапэ",

               (CircassianDialect.Eastern, 4) => "Мэлыжыхь",
               (CircassianDialect.Western, 4) => "Мэлылъфэгъу",

               (CircassianDialect.Eastern, 5) => "Накъыгъэ",
               (CircassianDialect.Western, 5) => "ЖъоныгъуакI",

               (CircassianDialect.Eastern, 6) => "Мэкъуауэгъуэ",
               (CircassianDialect.Western, 6) => "Мэкъуогъу",

               (CircassianDialect.Eastern, 7) => "Бадзэуэгъуэ",
               (CircassianDialect.Western, 7) => "Бэдзэогъу",

               (CircassianDialect.Eastern, 8) => "Шыщхьэӏу",
               (CircassianDialect.Western, 8) => "ШышъхьаIу",

               (CircassianDialect.Eastern, 9) => "Фокӏадэ",
               (CircassianDialect.Western, 9) => "Iоныгъу",

               (CircassianDialect.Eastern, 10) => "Жэпуэгъуэ",
               (CircassianDialect.Western, 10) => "Чъэпыогъу",

               (CircassianDialect.Eastern, 11) => "Щэкӏуэгъуэ",
               (CircassianDialect.Western, 11) => "ШэкIогъу",

               (CircassianDialect.Eastern, 12) => "Дыгъэгъазэ",
               (CircassianDialect.Western, 12) => "Тыгъэгъаз",
               _ => $"Month {circassianMonth}"
           };
        }
        #endregion
    }
}