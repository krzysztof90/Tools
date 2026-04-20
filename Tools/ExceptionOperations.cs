using System;

namespace Tools
{
    public static class ExceptionOperations
    {
        public static void Retry<T>(Action action, int retryCount) where T : Exception
        {
            int counter = retryCount;
            while (true)
            {
                try
                {
                    action();
                    break;
                }
                catch (T)
                {
                    if (--counter < 0)
                        throw;
                }
            }
        }
    }
}
