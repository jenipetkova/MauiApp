using System.Globalization;

namespace MauiApp1.Helpers
{
   
    public static class DateHelper
    {
        public static bool IsDateInCurrentWeek(DateTime date)
        {
            var calendar = CultureInfo.CurrentCulture.Calendar;
            var currentDay = DateTime.Today;

            var d1 = calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFullWeek, DayOfWeek.Monday);
            var d2 = calendar.GetWeekOfYear(currentDay, CalendarWeekRule.FirstFullWeek, DayOfWeek.Monday);

            return d1 == d2 && date.Year == currentDay.Year;
        }

        public static bool IsDateInCurrentMonth(DateTime date)
        {
            var current = DateTime.Today;
            return date.Month == current.Month && date.Year == current.Year;
        }
    }
}