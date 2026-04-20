using System;
using System.Net.Http;

namespace Tools
{
    public static class GoogleManager
    {
        private static DateTime NowUtc => DateTime.Now.ToUniversalTime();

        private static TimeSpan? timeShift;
        private static TimeSpan TimeShift => (TimeSpan)(timeShift ?? (timeShift = (GetServerDateTime() - NowUtc)));

        public static DateTime Now => NowUtc + TimeShift;

        public static DateTime GetServerDateTime()
        {
            using (HttpClient clientLocal = new HttpClient())
            using (HttpRequestMessage request = HttpOperations.CreateHttpRequestMessage(HttpMethod.Get, "https://www.google.com"))
            using (HttpResponseMessage response = HttpOperations.GetResponse(clientLocal, request))
                return response.Headers.Date.Value.UtcDateTime;
        }
    }
}
