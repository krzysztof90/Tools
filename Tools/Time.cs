using System;
using Tools.Enums;

namespace Tools
{
    public class Time
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Second { get; set; }
        public int Millisecond { get; set; }
        public Time(int hour, int minute, int second, int millisecond = 0)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
            //TODO 60s=1m
        }

        public static bool operator <(Time lhs, Time rhs)
        {
            return Compare(lhs, rhs, LessMore.Less);
        }
        public static bool operator >(Time lhs, Time rhs)
        {
            return Compare(lhs, rhs, LessMore.More);
        }
        private static bool Compare(Time lhs, Time rhs, LessMore lessMore)
        {
            return Compare(lhs.Hour, rhs.Hour, lessMore) || (Compare(lhs.Hour, rhs.Hour, LessMore.Equal) && (
                Compare(lhs.Minute, rhs.Minute, lessMore) || (Compare(lhs.Minute, rhs.Minute, LessMore.Equal) && (
                Compare(lhs.Second, rhs.Second, lessMore) || (Compare(lhs.Second, rhs.Second, LessMore.Equal) && (
                Compare(lhs.Millisecond, rhs.Millisecond, lessMore)))))));
        }
        private static bool Compare(int i1, int i2, LessMore lessMore)
        {
            switch (lessMore)
            {
                case LessMore.Equal:
                    return i1 == i2;
                case LessMore.Less:
                    return i1 < i2;
                case LessMore.More:
                    return i1 > i2;
                default:
                    throw new ArgumentException();
            }
        }
    }

    public static class TimeExtension
    {
        //TODO operacja tylko na dacie, bez czasu
        //public static DateTime GetLastDateTime(DateTime fromDateTime, DayOfWeek cycleStartDay, Time cycleStartTime)
        public static DateTime GetLastDateTime(DateTime fromDateTime, TimeZoneInfo timeZoneInfo, (DayOfWeek standardDay, Time standardTime, DayOfWeek daylightDay, Time daylightTime) cycleStart)
        {
            //TODO sprawdzanie standard/daylight dla return, a nie fromDateTime

            (DayOfWeek cycleStartDay, Time cycleStartTime) = !timeZoneInfo.IsDaylightSavingTime(fromDateTime) ? (cycleStart.daylightDay, cycleStart.daylightTime) : (cycleStart.standardDay, cycleStart.standardTime);

            DateTime lastDateTime;
            int daysGap = fromDateTime.DayOfWeek - cycleStartDay;
            if (daysGap < 0)
                daysGap += 7;
            if (daysGap == 0 && new Time(fromDateTime.Hour, fromDateTime.Minute, fromDateTime.Second, fromDateTime.Millisecond) < cycleStartTime)
                daysGap = 7;
            lastDateTime = DateTimeOperations.PartOfDateTime(fromDateTime - new TimeSpan(daysGap, 0, 0, 0), DateTimePeriod.Day);
            lastDateTime += new TimeSpan(0, cycleStartTime.Hour, cycleStartTime.Minute, cycleStartTime.Second, cycleStartTime.Millisecond);

            return lastDateTime;
        }

        public static DateTime GetLastDateTime(DateTime fromDateTime, (TimeZoneInfo timeZoneInfo, DayOfWeek day, Time time) cycleStart)
        {
            DateTime fromDateTimeMain = fromDateTime.Kind != DateTimeKind.Local ? TimeZoneInfo.ConvertTimeFromUtc(fromDateTime, cycleStart.timeZoneInfo) : fromDateTime;

            DateTime lastDateTime;
            int daysGap = fromDateTimeMain.DayOfWeek - cycleStart.day;
            if (daysGap < 0)
                daysGap += 7;
            if (daysGap == 0 && new Time(fromDateTimeMain.Hour, fromDateTimeMain.Minute, fromDateTimeMain.Second, fromDateTimeMain.Millisecond) < cycleStart.time)
                daysGap = 7;
            lastDateTime = DateTimeOperations.PartOfDateTime(fromDateTimeMain - new TimeSpan(daysGap, 0, 0, 0), DateTimePeriod.Day);
            lastDateTime += new TimeSpan(0, cycleStart.time.Hour, cycleStart.time.Minute, cycleStart.time.Second, cycleStart.time.Millisecond);

            //return lastDateTime;
            return TimeZoneInfo.ConvertTimeToUtc(lastDateTime, cycleStart.timeZoneInfo);
        }

        //public static DateTime GetNextDateTime(DateTime fromDateTime, DayOfWeek cycleStartDay, Time cycleStartTime)
        public static DateTime GetNextDateTime(DateTime fromDateTime, TimeZoneInfo timeZoneInfo, (DayOfWeek standardDay, Time standardTime, DayOfWeek daylightDay, Time daylightTime) cycleStart)
        {
            //TODO + albo - 1 jeżeli różnica czy standard/daylight
            return GetLastDateTime(fromDateTime, timeZoneInfo, cycleStart) + new TimeSpan(7, 0, 0, 0);
        }

        public static DateTime GetNextDateTime(DateTime fromDateTime, (TimeZoneInfo timeZoneInfo, DayOfWeek day, Time time) cycleStart)
        {
            //TODO + albo - 1 jeżeli różnica czy standard/daylight
            return GetLastDateTime(fromDateTime, cycleStart) + new TimeSpan(7, 0, 0, 0);
        }

        public static TimeSpan GetTicks(this DateTime dateTime)
        {
            //TODO bez konwersji na UTC (dodatkowa metoda)
            return TimeZoneInfo.ConvertTimeToUtc(dateTime) - new DateTime(1970, 1, 1);
        }
    }
}
