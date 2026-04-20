using System;
using Tools;
using System.Net.Http;
using HtmlAgilityPack;

namespace ToolsNugetExtensionHtmlAgilityPack
{
    public static class HttpOperationsHtmlAgilityPack
    {
        private static HtmlDocument Convert(string responseStr)
        {
            HtmlDocument document = new HtmlDocument();
            document.LoadHtml(responseStr);
            return document;
        }

        public static HtmlDocument GetResponseContentObject(HttpClient client, HttpRequestMessage request)
        {
            string responseStr = HttpOperations.GetResponseContentString(client, request);
            return Convert(responseStr);
        }
        public static HtmlDocument GetResponseGetContentObject(HttpClient client, string requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentString(client, requestUri);
            return Convert(responseStr);
        }
        public static HtmlDocument GetResponseGetContentObject(HttpClient client, Uri requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentString(client, requestUri);
            return Convert(responseStr);
        }

        public static HtmlDocument GetResponseContentEncodingObject(HttpClient client, HttpRequestMessage request)
        {
            string responseStr = HttpOperations.GetResponseContentStringEncoding(client, request);
            return Convert(responseStr);
        }
        public static HtmlDocument GetResponseGetContentEncodingObject(HttpClient client, string requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentStringEncoding(client, requestUri);
            return Convert(responseStr);
        }
        public static HtmlDocument GetResponseGetContentEncodingObject(HttpClient client, Uri requestUri)
        {
            string responseStr = HttpOperations.GetResponseGetContentStringEncoding(client, requestUri);
            return Convert(responseStr);
        }
    }
}
