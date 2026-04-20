using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;

namespace ToolsNetCore
{
    public static class HttpTools
    {
        public static string CreateRequestQuery(string builderQuery, IEnumerable<KeyValuePair<string, string>> parameters)
        {
            NameValueCollection query = HttpUtility.ParseQueryString(builderQuery);
            foreach (KeyValuePair<string, string> parameter in parameters)
                query[parameter.Key] = parameter.Value;
            return query.ToString();
        }
    }
}
