using Android.App;
using Android.OS;
using System;
using Tools;

namespace ToolsAndroid
{
    public static class AlarmManagerOperations
    {
        public static void SetAlarm(this AlarmManager alarmManager, DateTime time, PendingIntent pendingIntent)
        {
            long startTime = (long)time.GetTicks().TotalMilliseconds;
            if (Build.VERSION.SdkInt < BuildVersionCodes.M)
            {
                if (Build.VERSION.SdkInt >= BuildVersionCodes.Kitkat)
                    alarmManager.SetExact(AlarmType.RtcWakeup, startTime, pendingIntent);
                else
                    alarmManager.Set(AlarmType.RtcWakeup, startTime, pendingIntent);
            }
            else
                alarmManager.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, startTime, pendingIntent);
        }
    }
}
