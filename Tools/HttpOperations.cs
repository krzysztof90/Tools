using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Tools
{
    public static class HttpOperations
    {
        public static IEnumerable<KeyValuePair<string, string>> EmptyParameters => new KeyValuePair<string, string>[] { };

        public static CookieCollection ToCookieCollection(this CookieContainer cookieJar)
        {
            CookieCollection cookieCollection = new CookieCollection();

            Hashtable table = (Hashtable)cookieJar.GetType().InvokeMember("m_domainTable", BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.Instance, null, cookieJar, new object[] { });

            foreach (object tableKey in table.Keys)
            {
                string tableKeyMain = (string)tableKey;

                SortedList list = (SortedList)table[tableKey].GetType().InvokeMember("m_list", BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.Instance, null, table[tableKey], new object[] { });

                foreach (object listKey in list.Keys)
                {
                    string url = "https://" + SimplifyDomain((string)tableKey) + (string)listKey;
                    cookieCollection.Add(cookieJar.GetCookies(new Uri(url)));
                }
            }

            return cookieCollection;
        }

        public static Cookie GetCookie(this CookieCollection cookies, string domain, string name, bool regex = false)
        {
            foreach (Cookie cookie in cookies)
            {
                if ((domain == null || DomainEquals(cookie.Domain, domain))
                    && ((!regex && cookie.Name == name)
                        || (regex && Regex.IsMatch(cookie.Name, name))))
                    return cookie;
            }
            return null;
        }

        public static Cookie GetCookie(this CookieCollection cookies, string name, bool regex = false)
        {
            return GetCookie(cookies, null, name, regex);
        }

        public static Cookie GetCookie(this CookieContainer cookies, string domain, string name, bool regex = false)
        {
            return cookies.ToCookieCollection().GetCookie(domain, name, regex);
        }

        public static Cookie GetCookie(this HttpClientHandler handler, string domain, string name, bool regex = false)
        {
            return handler.CookieContainer.GetCookie(domain, name, regex);
        }

        public static Cookie GetCookie(this CookieContainer cookies, string name, bool regex = false)
        {
            return GetCookie(cookies, null, name, regex);
        }

        public static bool ContainsCookie(this CookieCollection cookies, string domain, string name, bool regex = false)
        {
            return GetCookie(cookies, domain, name, regex) != null;
        }

        public static bool ContainsCookie(this CookieContainer cookies, string domain, string name, bool regex = false)
        {
            return cookies.ToCookieCollection().ContainsCookie(domain, name, regex);
        }

        public static bool ContainsCookie(this HttpClientHandler handler, string domain, string name, bool regex = false)
        {
            return handler.CookieContainer.ContainsCookie(domain, name, regex);
        }

        public static void SetCookies(this HttpClientHandler handler, HttpResponseMessage response)
        {
            KeyValuePair<string, IEnumerable<string>> cookieHeader = response.Headers.FirstOrDefault(h => h.Key == "Set-Cookie");
            if (!cookieHeader.Equals(default(KeyValuePair<string, IEnumerable<string>>)))
            {
                DateTime responseTime = response.Headers.Date.Value.LocalDateTime;
                foreach (string setCookie in cookieHeader.Value)
                    handler.CookieContainer.Add(ParseCookieString(setCookie, responseTime));
            }
        }

        private static CookieCollection ParseCookieString(string cookieString, DateTime responseTime)
        {
            bool secure = false;
            bool httpOnly = false;
            string domainFromCookie = null;
            string path = null;
            DateTime expires = DateTime.MinValue;
            Int64 maxAge = 0;
            int version = 0;

            List<(string key, string value)> cookiesValues = new List<(string, string)>();

            foreach (string cookieValuePairString in cookieString.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
            {
                IEnumerable<string> pairArr = cookieValuePairString.Split('=').Select(p => p.Trim());

                string propertyName = pairArr.ElementAt(0);
                if (pairArr.Count() == 1)
                {
                    if (StringOperations.Equals(propertyName, "httponly", true))
                        httpOnly = true;
                    else if (StringOperations.Equals(propertyName, "secure", true))
                        secure = true;
                    else
                        throw new InvalidOperationException();
                    continue;
                }

                string propertyValue = pairArr.ElementAt(1);
                if (StringOperations.Equals(propertyName, "domain", true))
                    domainFromCookie = propertyValue;
                else if (StringOperations.Equals(propertyName, "path", true))
                    path = propertyValue;
                else if (StringOperations.Equals(propertyName, "expires", true))
                    expires = DateTime.Parse(propertyValue);
                else if (StringOperations.Equals(propertyName, "max-age", true))
                    maxAge = Int64.Parse(propertyValue);
                else if (StringOperations.Equals(propertyName, "version", true))
                    version = Int32.Parse(propertyValue);
                else
                    cookiesValues.Add((propertyName, propertyValue));
            }

            CookieCollection cookieCollection = new CookieCollection();

            if (String.IsNullOrEmpty(domainFromCookie))
            {
                //throw new InvalidOperationException();
            }
            else
            {
                foreach ((string key, string value) in cookiesValues)
                {
                    Cookie cookie = new Cookie(key, value, path, domainFromCookie)
                    {
                        Secure = secure,
                        HttpOnly = httpOnly
                    };
                    //If we defined both Max-Age and Expires then the Max-Age takes the higher preference
                    if (maxAge != 0)
                        cookie.Expires = responseTime.AddSeconds(maxAge);
                    else if (expires != DateTime.MinValue)
                        cookie.Expires = expires;
                    //cookie.Version = version; //powoduje problemy przy dodawaniu do CookieContainer

                    cookieCollection.Add(cookie);
                }
            }

            return cookieCollection;
        }

        private static bool DomainEquals(string domain1, string domain2)
        {
            return StringOperations.Equals(SimplifyDomain(domain1), SimplifyDomain(domain2), true);
        }

        private static string SimplifyDomain(string domain)
        {
            return domain[0] == '.' ? domain.Substring(1) : domain;
        }

        private static HttpRequestMessage CreateHttpRequestMessage(HttpMethod method, string requestUri)
        {
            return new HttpRequestMessage(method, requestUri);
        }
        private static HttpRequestMessage CreateHttpRequestMessage(HttpMethod method, Uri requestUri)
        {
            return new HttpRequestMessage(method, requestUri);
        }

        private static void AddMessageHeaders(HttpRequestMessage request, IEnumerable<(string name, string value)> headers)
        {
            if (headers != null)
                foreach ((string, string) header in headers)
                    request.Headers.Add(header.Item1, header.Item2);
        }
        private static void AddContent(HttpRequestMessage request, HttpContent content)
        {
            if (content != null)
                request.Content = content;
        }

        public static HttpRequestMessage CreateHttpRequestMessage(HttpMethod method, string requestUri, IEnumerable<(string name, string value)> headers = null)
        {
            HttpRequestMessage request = CreateHttpRequestMessage(method, requestUri);
            AddMessageHeaders(request, headers);
            return request;
        }
        public static HttpRequestMessage CreateHttpRequestMessage(HttpMethod method, Uri requestUri, IEnumerable<(string name, string value)> headers = null)
        {
            HttpRequestMessage request = CreateHttpRequestMessage(method, requestUri);
            AddMessageHeaders(request, headers);
            return request;
        }

        public static HttpRequestMessage CreateHttpRequestMessageContent(HttpMethod method, string requestUri, HttpContent content, IEnumerable<(string name, string value)> headers = null)
        {
            HttpRequestMessage request = CreateHttpRequestMessage(method, requestUri, headers);
            AddContent(request, content);
            return request;
        }
        public static HttpRequestMessage CreateHttpRequestMessageContent(HttpMethod method, Uri requestUri, HttpContent content, IEnumerable<(string name, string value)> headers = null)
        {
            HttpRequestMessage request = CreateHttpRequestMessage(method, requestUri, headers);
            AddContent(request, content);
            return request;
        }

        public static HttpRequestMessage CreateHttpRequestMessageForm(HttpMethod method, string requestUri, IEnumerable<KeyValuePair<string, string>> parameters, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, parameters != null ? new FormUrlEncodedContent(parameters) : null, headers);
        }
        public static HttpRequestMessage CreateHttpRequestMessageForm(HttpMethod method, Uri requestUri, IEnumerable<KeyValuePair<string, string>> parameters, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, parameters != null ? new FormUrlEncodedContent(parameters) : null, headers);
        }

        public static HttpRequestMessage CreateHttpRequestMessageJson(HttpMethod method, string requestUri, string jsonContent, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, jsonContent != null ? new StringContent(jsonContent, Encoding.UTF8, "application/json") : null, headers);
        }
        public static HttpRequestMessage CreateHttpRequestMessageJson(HttpMethod method, Uri requestUri, string jsonContent, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, jsonContent != null ? new StringContent(jsonContent, Encoding.UTF8, "application/json") : null, headers);
        }

        public static HttpRequestMessage CreateHttpRequestMessageGwtRpc(HttpMethod method, string requestUri, string content, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, content != null ? new StringContent(content, Encoding.UTF8, "text/x-gwt-rpc") : null, headers);
        }
        public static HttpRequestMessage CreateHttpRequestMessageGwtRpc(HttpMethod method, Uri requestUri, string content, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, content != null ? new StringContent(content, Encoding.UTF8, "text/x-gwt-rpc") : null, headers);
        }

        public static HttpRequestMessage CreateHttpRequestMessageText(HttpMethod method, string requestUri, string content, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, content != null ? new StringContent(content) : null, headers);
        }
        public static HttpRequestMessage CreateHttpRequestMessageText(HttpMethod method, Uri requestUri, string content, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageContent(method, requestUri, content != null ? new StringContent(content) : null, headers);
        }

        public static HttpRequestMessage CreateHttpRequestMessageEmpty(HttpMethod method, string requestUri, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageText(method, requestUri, String.Empty, headers);
        }
        public static HttpRequestMessage CreateHttpRequestMessageEmpty(HttpMethod method, Uri requestUri, IEnumerable<(string name, string value)> headers = null)
        {
            return CreateHttpRequestMessageText(method, requestUri, String.Empty, headers);
        }

        public static HttpResponseMessage GetResponse(HttpClient client, HttpRequestMessage request, HttpCompletionOption completionOption = default)
        {
            if (completionOption != default)
                return client.SendAsync(request, completionOption).Result;
            return client.SendAsync(request).Result;
        }
        public static HttpResponseMessage GetResponseGet(HttpClient client, string requestUri)
        {
            return client.GetAsync(requestUri).Result;
        }
        public static HttpResponseMessage GetResponseGet(HttpClient client, Uri requestUri)
        {
            return client.GetAsync(requestUri).Result;
        }

        private static void ProcessContent(HttpResponseMessage response, Action<HttpContent> contentAction)
        {
            using (HttpContent content = response.Content)
            {
                contentAction(content);
            }
        }
        private static T ProcessContent<T>(HttpResponseMessage response, Func<HttpContent, T> contentAction)
        {
            using (HttpContent content = response.Content)
            {
                return contentAction(content);
            }
        }

        private static string GetContentString(HttpResponseMessage response)
        {
            return ProcessContent<string>(response, (content) =>
                {
                    string responseStr = content.ReadAsStringAsync().Result;
                    return responseStr;
                });
        }
        private static string GetContentStringEncoding(HttpResponseMessage response)
        {
            return ProcessContent<string>(response, (content) =>
                {
                    string responseStr = Encoding.UTF8.GetString(content.ReadAsByteArrayAsync().Result);
                    return responseStr;
                });
        }
        private static void ProcessContentStream(HttpResponseMessage response, Action<Stream, string> processStreamAction)
        {
            ProcessContent(response, (content) =>
                {
                    Stream contentStream = content.ReadAsStreamAsync().Result;
                    string rawFileName = response.Content.Headers.ContentDisposition.FileName ?? response.Content.Headers.ContentDisposition.FileNameStar;
                    processStreamAction(contentStream, rawFileName);
                });
        }

        public static string GetResponseContentString(HttpClient client, HttpRequestMessage request)
        {
            using (HttpResponseMessage response = HttpOperations.GetResponse(client, request))
                return GetContentString(response);
        }
        public static string GetResponseGetContentString(HttpClient client, string requestUri)
        {
            using (HttpResponseMessage response = HttpOperations.GetResponseGet(client, requestUri))
                return GetContentString(response);
        }
        public static string GetResponseGetContentString(HttpClient client, Uri requestUri)
        {
            using (HttpResponseMessage response = HttpOperations.GetResponseGet(client, requestUri))
                return GetContentString(response);
        }

        public static string GetResponseContentStringEncoding(HttpClient client, HttpRequestMessage request)
        {
            using (HttpResponseMessage response = HttpOperations.GetResponse(client, request))
                return GetContentStringEncoding(response);
        }
        public static string GetResponseGetContentStringEncoding(HttpClient client, string requestUri)
        {
            using (HttpResponseMessage response = HttpOperations.GetResponseGet(client, requestUri))
                return GetContentStringEncoding(response);
        }
        public static string GetResponseGetContentStringEncoding(HttpClient client, Uri requestUri)
        {
            using (HttpResponseMessage response = HttpOperations.GetResponseGet(client, requestUri))
                return GetContentStringEncoding(response);
        }

        public static void ProcessResponseContentStream(HttpClient client, HttpRequestMessage request, Action<Stream, string> processStreamAction)
        {
            using (HttpResponseMessage response = HttpOperations.GetResponse(client, request))
                ProcessContentStream(response, processStreamAction);
        }
    }
}
