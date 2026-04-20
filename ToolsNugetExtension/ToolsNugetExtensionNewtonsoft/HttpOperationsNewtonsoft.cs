using Newtonsoft.Json;
using System;
using System.Net.Http;
using Tools;

namespace ToolsNugetExtensionNewtonsoft
{
    public static class HttpOperationsNewtonsoft
    {
        private static T Convert<T>(string responseStr)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(responseStr);
            }
            catch (JsonReaderException)
            {
                throw new JsonConvertException(responseStr);
            }
        }

        public static T GetResponseContentObject<T>(HttpClient client, HttpRequestMessage request)
        {
            string responseStr = HttpOperations.GetResponseContentString(client, request);
            return Convert<T>(responseStr);
        }
        public static T GetResponseGetContentObject<T>(HttpClient client, string requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentString(client, requestUri);
            return Convert<T>(responseStr);
        }
        public static T GetResponseGetContentObject<T>(HttpClient client, Uri requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentString(client, requestUri);
            return Convert<T>(responseStr);
        }

        public static T GetResponseContentEncodingObject<T>(HttpClient client, HttpRequestMessage request)
        {
            string responseStr = HttpOperations.GetResponseContentStringEncoding(client, request);
            return Convert<T>(responseStr);
        }
        public static T GetResponseGetContentEncodingObject<T>(HttpClient client, string requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentStringEncoding(client, requestUri);
            return Convert<T>(responseStr);
        }
        public static T GetResponseGetContentEncodingObject<T>(HttpClient client, Uri requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentStringEncoding(client, requestUri);
            return Convert<T>(responseStr);
        }
    }
}
