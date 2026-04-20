using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using Tools;

namespace ToolsWeb
{
    public static class WebOperations
    {
        public static string BuildUrl(UriBuilder uriBuilder, List<(string key, string value)> parameters)
        {
            NameValueCollection query = HttpUtility.ParseQueryString(uriBuilder.Query);
            if (parameters != null)
                foreach ((string key, string value) parameter in parameters)
                    query[parameter.key] = parameter.value;
            uriBuilder.Query = /*!additionalEscape ?*/ query.ToString() /* Uri.EscapeDataString(HttpUtility.UrlDecode(query.ToString()))*/;

            return uriBuilder.ToString();
        }

        public static string BuildUrlWithQuery(Uri uri, List<(string key, string value)> parameters)
        {
            UriBuilder uriBuilder = new UriBuilder(uri);

            return BuildUrl(uriBuilder, parameters);
        }

        public static string BuildUrlWithQuery(string url, List<(string key, string value)> parameters)
        {
            UriBuilder uriBuilder;

            if (Uri.TryCreate(url, UriKind.Absolute, out Uri uri))
                uriBuilder = new UriBuilder(uri);
            else
            {
                uriBuilder = new UriBuilder();
                uriBuilder.Scheme = null;
                uriBuilder.Host = null;
                uriBuilder.Path = url.SubstringToEx("?").SubstringToEx("#");
                if (url.Contains("#"))
                    uriBuilder.Fragment = url.SubstringFromEx("#");
                if (url.Contains("?"))
                    uriBuilder.Query = url.SubstringFromEx("?").SubstringToEx("#");
            }

            return BuildUrl(uriBuilder, parameters);
        }

        public static string BuildUrlWithQuery(string baseUrl, string url, List<(string key, string value)> parameters)
        {
            return BuildUrlWithQuery(new Uri(new Uri(baseUrl), url), parameters);
        }
    }
}
