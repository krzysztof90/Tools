using System;
using Tools.Enums;

namespace Tools
{
    public class HttpContentMediaTypeValueAttribute : Attribute
    {
        public string Name { get; set; }

        public HttpContentMediaTypeValueAttribute(string name)
        {
            Name = name;
        }
    }

    public static class HttpContentMediaTypeValueManager
    {
        public static string GetTypeValue(HttpContentMediaType mediaType)
        {
            return AttributeOperations.GetEnumAttribute(mediaType, (HttpContentMediaTypeValueAttribute mediaTypeValue) => mediaTypeValue.Name);
        }
        public static bool EqualsMediaType(this string headerValueMediaType, HttpContentMediaType httpContentMediaType)
        {
            return headerValueMediaType == GetTypeValue(httpContentMediaType);
        }
    }
}
