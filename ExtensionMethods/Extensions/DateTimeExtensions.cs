using System.Globalization;
namespace System
{
    static class DateTimeExtensions
    {
        public static string ElapsedTime(this DateTime dateTimeObj)
        {
            TimeSpan duration = DateTime.Now.Subtract(dateTimeObj);

            if(duration.TotalHours < 24)
            {
                return $"{duration.TotalHours.ToString("F1", CultureInfo.InvariantCulture)} Hours";
            }
            else
            {
                return $"{duration.TotalDays.ToString("F1", CultureInfo.InvariantCulture)} Days";
            }
        }

    }
}
