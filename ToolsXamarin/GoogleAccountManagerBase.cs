using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ToolsNugetExtensionXamarin;
using ToolsXamarin.Pages;
using Xamarin.Auth;
using Xamarin.Forms;
using static ToolsXamarin.GoogleJsonResponse;

namespace ToolsXamarin
{
    public abstract class GoogleAccountManagerBase
    {
        public OAuth2Authenticator Authenticator { get; set; }
        public GoogleAccountPageBase GoogleAccountPage { get; set; }

        public Account Account;
        public JsonResponseUser User { get; private set; }

        public static Exception UnknownHostExceptionExample
        {
            get
            {
                IUnknownHostExceptionManager unknownHostExceptionManager = DependencyService.Resolve<IUnknownHostExceptionManager>();
                return unknownHostExceptionManager?.GetUnknownHostException();
            }
        }

        protected abstract string AppName { get; }
        protected abstract string GoogleAndroidClientId { get; }
        protected abstract string GoogleScope { get; }
        protected abstract string GoogleAndroidRedirectUrl { get; }

        public GoogleAccountManagerBase()
        {
            Account = SecureStorageAccountStore.FindAccountsForServiceAsync(AppName).Result.FirstOrDefault();
        }

        public void CreateAuthenticator(bool withEvents)
        {
            //Xamarin.Auth.CustomTabsConfiguration.CustomTabsClosingMessage = null;

            OAuth2Authenticator authenticator = new OAuth2Authenticator(
                GoogleAndroidClientId,
                null,
                GoogleScope,
                new Uri("https://accounts.google.com/o/oauth2/auth"),
                new Uri(GoogleAndroidRedirectUrl),
                new Uri("https://www.googleapis.com/oauth2/v4/token"),
                null,
                true);

            Authenticator = authenticator;

            if (withEvents)
                AssignAuthenticatorEvents();
        }

        private void AssignAuthenticatorEvents()
        {
            Authenticator.Completed += OnAuthCompleted;
            Authenticator.Error += OnAuthError;
        }

        private void RemoveAuthenticatorEvents()
        {
            Authenticator.Completed -= OnAuthCompleted;
            Authenticator.Error -= OnAuthError;
        }

        private void OnAuthCompleted(object sender, AuthenticatorCompletedEventArgs e)
        {
            RemoveAuthenticatorEvents();

            if (e.IsAuthenticated)
            {
                SetAccount(e.Account);

                TryLogin();
            }
        }

        private void OnAuthError(object sender, AuthenticatorErrorEventArgs e)
        {
            RemoveAuthenticatorEvents();
        }

        public bool TryLogin(bool openPage = true)
        {
            bool success = Account != null && GetData();
            if (success && openPage)
                GoogleAccountPage.ChangeDesign(true);

            return success;
        }

        protected T GetRequest<T>(HttpMethod method, string url, IDictionary<string, string> parameters = null, string body = null)
        {
            OAuth2RequestEx request = new OAuth2RequestEx(method.Method, new Uri(url), parameters, Account);
            if (body != null)
                request.SetRequestJsonBody(body);
            try
            {
                Xamarin.Auth.Response response = request.GetResponseAsync().Result;
                string responseStr = response.GetResponseTextAsync().Result;
                return JsonConvert.DeserializeObject<T>(responseStr);
            }
            catch (AggregateException exception) when (AggregateExceptionIsUnknownHostException(exception))
            {
                throw new NoInternetException();
            }
        }

        public static bool AggregateExceptionIsUnknownHostException(AggregateException exception)
        {
            return exception.InnerExceptions.Count == 1 && exception.InnerException.GetType().IsInstanceOfType(UnknownHostExceptionExample);
        }

        public bool GetData(bool refresh = true)
        {
            User = GetRequest<JsonResponseUser>(HttpMethod.Get, "https://www.googleapis.com/oauth2/v2/userinfo");

            if (User.error != null)
            {
                if (!refresh)
                    return false;

                RefreshAccount();
                return GetData(false);
            }

            return true;
        }

        public void RefreshAccount()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string> { { "refresh_token", Account.Properties["refresh_token"] }, { "client_id", GoogleAndroidClientId }, { "grant_type", "refresh_token" } };

            CreateAuthenticator(false);

            try
            {
                IDictionary<string, string> newAccountProperties = Authenticator.RequestAccessTokenAsync(dictionary).Result;
                foreach (KeyValuePair<string, string> accountProperty in newAccountProperties)
                    Account.Properties[accountProperty.Key] = accountProperty.Value;
                SetAccount(Account);
            }
            catch (AggregateException exception) when (exception.InnerExceptions.Count == 1 && exception.InnerException.GetType() == typeof(AuthException))
            {
                SetAccount(null);

                //TODO throw nowy typ
                throw;
            }
        }

        public void SetAccount(Account _account)
        {
            ClearAccount();
            Account = _account;
            Task.Run(async () => { await SecureStorageAccountStore.SaveAsync(Account, AppName); }).Wait();
        }

        public void ClearAccount()
        {
            if (Account != null)
                Task.Run(async () => { await SecureStorageAccountStore.DeleteAsync(Account, AppName); }).Wait();
            Account = null;
        }
    }
}
