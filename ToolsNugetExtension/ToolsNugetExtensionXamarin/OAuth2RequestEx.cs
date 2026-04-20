using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Xamarin.Auth;

namespace ToolsNugetExtensionXamarin
{
    public class OAuth2RequestEx : OAuth2Request
    {
        public OAuth2RequestEx(string method, Uri url, IDictionary<string, string> parameters, Account account) : base(method, url, parameters, account)
        {
        }

        public virtual void SetRequestJsonBody(string body)
        {
            HttpRequestMessage request = this.GetPreparedWebRequest();
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        }
    }
}