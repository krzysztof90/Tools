using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Auth;
using Xamarin.Essentials;

namespace ToolsNugetExtensionXamarin
{
    public class SecureStorageAccountStore
    {
        private static async Task ModifyAccountsListAsync(Account account, string serviceId, IEnumerable<Account> newAccounts)
        {
            List<Account> accounts = await FindAccountsForServiceAsync(serviceId);

            accounts.RemoveAll(a => a == null || a.Username == account.Username);

            if (newAccounts != null)
                accounts.AddRange(newAccounts);

            string json = JsonConvert.SerializeObject(accounts);

            await SecureStorage.SetAsync(serviceId, json);
        }

        public static async Task DeleteAsync(Account account, string serviceId)
        {
            await ModifyAccountsListAsync(account, serviceId, null);
        }

        public static async Task SaveAsync(Account account, string serviceId)
        {
            await ModifyAccountsListAsync(account, serviceId, new List<Account>() { account });
        }

        public static async Task<List<Account>> FindAccountsForServiceAsync(string serviceId)
        {
            string json = await SecureStorage.GetAsync(serviceId);
            return json != null ? JsonConvert.DeserializeObject<List<Account>>(json) : new List<Account>();
        }
    }
}
