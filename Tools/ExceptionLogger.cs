using System;
using System.Runtime.ExceptionServices;

namespace Tools
{
    public class ExceptionLogger
    {
        public static void LogExceptions(Action<Exception> logAction)
        {
            AppDomain.CurrentDomain.FirstChanceException += new EventHandler<FirstChanceExceptionEventArgs>((object sender, FirstChanceExceptionEventArgs e) =>
            {
                logAction(e.Exception);
            });
        }
    }
}
