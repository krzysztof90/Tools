using System;
using System.Globalization;
using System.Text;
using Tools.Enums;

namespace Tools
{
    public static class DateTimeOperations
    {
        public static DateTime CreateDateTime(DateTime date, TimeSpan time)
        {
            return new DateTime(date.Date.Ticks + time.Ticks);
        }

        public static DateTime EpochToDateTime(long epoch)
        {
            if (epoch > 253402300799)
                return EpochToDateTime(epoch / 1000);

            return DateTimeOffset.FromUnixTimeSeconds(epoch).UtcDateTime.ToLocalTime();
        }

        public static DateTime PartOfDateTime(this DateTime dateTime, DateTimePeriod wholePart)
        {
            return new DateTime(
                wholePart <= DateTimePeriod.Year ? dateTime.Year : 0,
                wholePart <= DateTimePeriod.Month ? dateTime.Month : 1,
                wholePart <= DateTimePeriod.Day ? dateTime.Day : 1,
                wholePart <= DateTimePeriod.Hour ? dateTime.Hour : 0,
                wholePart <= DateTimePeriod.Minute ? dateTime.Minute : 0,
                wholePart <= DateTimePeriod.Second ? dateTime.Second : 0,
                wholePart <= DateTimePeriod.Milisecond ? dateTime.Millisecond : 0);
        }

        public static string Display(this DateTime value, string format)
        {
            return value.ToString(format, CultureInfo.CreateSpecificCulture("es-ES"));
        }

        public static string Formatted(this TimeSpan timeSpan, DateTimePeriod periodFrom, DateTimePeriod periodTo)
        {
            if (periodFrom < periodTo)
                throw new ArgumentException();

            if (timeSpan.Ticks < 0)
                return "-" + Formatted(new TimeSpan(-timeSpan.Ticks), periodFrom, periodTo);

            DateTimePeriod periodFromMain = periodFrom;
            if (periodFromMain > DateTimePeriod.Day)
                periodFromMain = DateTimePeriod.Day;
            DateTimePeriod periodToMain = periodTo;
            if (periodToMain > DateTimePeriod.Day)
                periodToMain = DateTimePeriod.Day;

            StringBuilder result = new StringBuilder();
            for (DateTimePeriod period = periodFromMain; period >= periodToMain; period--)
            {
                if (period == periodFromMain)
                    result.Append(TotalPartOfTimeSpan(timeSpan, period).ToString($"D{CiphersNumber(period)}"));
                else
                {
                    result.Append(":");
                    result.Append(PartOfTimeSpan(timeSpan, period).ToString($"D{CiphersNumber(period)}"));
                }
            }

            return result.ToString();
        }

        private static int PartOfTimeSpan(TimeSpan timeSpan, DateTimePeriod part)
        {
            switch (part)
            {
                case DateTimePeriod.Day:
                    return timeSpan.Days;
                case DateTimePeriod.Hour:
                    return timeSpan.Hours;
                case DateTimePeriod.Minute:
                    return timeSpan.Minutes;
                case DateTimePeriod.Second:
                    return timeSpan.Seconds;
                case DateTimePeriod.Milisecond:
                    return timeSpan.Milliseconds;
                default:
                    throw new NotImplementedException();
            }
        }

        private static int TotalPartOfTimeSpan(TimeSpan timeSpan, DateTimePeriod part)
        {
            switch (part)
            {
                case DateTimePeriod.Day:
                    return (int)timeSpan.TotalDays;
                case DateTimePeriod.Hour:
                    return (int)timeSpan.TotalHours;
                case DateTimePeriod.Minute:
                    return (int)timeSpan.TotalMinutes;
                case DateTimePeriod.Second:
                    return (int)timeSpan.TotalSeconds;
                case DateTimePeriod.Milisecond:
                    return (int)timeSpan.TotalMilliseconds;
                default:
                    throw new NotImplementedException();
            }
        }

        public static int CiphersNumber(DateTimePeriod part)
        {
            switch (part)
            {
                case DateTimePeriod.Year:
                    return 0;
                case DateTimePeriod.Month:
                    return 0;
                case DateTimePeriod.Day:
                    return 0;
                case DateTimePeriod.Hour:
                    return 0;
                case DateTimePeriod.Minute:
                    return 2;
                case DateTimePeriod.Second:
                    return 2;
                case DateTimePeriod.Milisecond:
                    return 3;
                default:
                    throw new NotImplementedException();
            }
        }

        public static (int year, int month) GetNextMonth((int year, int month) date)
        {
            DateTime nextMonth = new DateTime(date.year, date.month, 1).AddMonths(1);
            return (nextMonth.Year, nextMonth.Month);
        }

        public static DateTime GetMonthFirstDay((int year, int month) date)
        {
            return new DateTime(date.year, date.month, 1);
        }

        public static DateTime GetMonthLastDay((int year, int month) date)
        {
            return new DateTime(date.year, date.month, DateTime.DaysInMonth(date.year, date.month));
        }
    }
}
