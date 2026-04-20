using System;

namespace ToolsXamarin
{
    public interface IAlarmManager
    {
        void SetAlarm(DateTime time);
        void Cancel();
    }
}
