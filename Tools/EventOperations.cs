using System;
using System.Collections.Generic;
using System.Linq;

namespace Tools
{
    public static class EventOperations
    {
        public static IEnumerable<T> GetEventResult<T>(this Func<T> function)
        {
            if (function == null)
                yield break;

            foreach (Func<T> d in function.GetInvocationList().Cast<Func<T>>())
                yield return d();
        }
    }
}
