using System;
using System.Threading.Tasks;
using Xamarin.Auth;
using Xamarin.Auth.Presenters;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace ToolsXamarin.Pages
{
    public delegate Task AsyncEventHandler(object sender, EventArgs e);

    public abstract class GoogleAccountPage<M> : GoogleAccountPageBase where M : GoogleAccountManagerBase
    {
        protected new M AccountManager
        {
            get
            {
                return (M)base.AccountManager;
            }
            set
            {
                base.AccountManager = value;
            }
        }

        protected abstract M NewAccountManager { get; }

        public GoogleAccountPage() : base()
        {
            AccountManager = NewAccountManager;
            AccountManager.GoogleAccountPage = this;
        }
    }

    [XamlCompilation(XamlCompilationOptions.Compile)]
    public abstract partial class GoogleAccountPageBase : ContentPage
    {
        protected GoogleAccountManagerBase AccountManager;

        private bool loaded;

        public GoogleAccountPageBase()
        {
            InitializeComponent();

            loaded = false;

            ChangeDesign(false);
        }

        protected Button AddButton(string text, EventHandler clicked)
        {
            Button newButton = new Button { Text = text };
            if (clicked != null)
                newButton.Clicked += (object sender, EventArgs e) =>
                {
                    try
                    {
                        clicked.Invoke(sender, e);
                    }
                    catch (NoInternetException)
                    {
                        CatchInternetException();
                    }
                };
            loggedInLayout.Children.Add(newButton);
            return newButton;
        }

        protected ToolbarItem AddToolbarItem(string text, EventHandler clicked)
        {
            ToolbarItem newToolbarItem = new ToolbarItem { Text = text, Order = ToolbarItemOrder.Primary, Priority = 0 };
            if (clicked != null)
                newToolbarItem.Clicked += (object sender, EventArgs e) =>
                {
                    try
                    {
                        clicked.Invoke(sender, e);
                    }
                    catch (NoInternetException)
                    {
                        CatchInternetException();
                    }
                };
            this.ToolbarItems.Add(newToolbarItem);
            return newToolbarItem;
        }

        protected Button AddButton(string text, AsyncEventHandler clicked)
        {
            Button newButton = new Button { Text = text };
            if (clicked != null)
                newButton.Clicked += async (object sender, EventArgs e) =>
                {
                    try
                    {
                        await clicked.Invoke(sender, e);
                    }
                    catch (NoInternetException)
                    {
                        CatchInternetException();
                    }
                };
            loggedInLayout.Children.Add(newButton);
            return newButton;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (!loaded)
            {
                TryLogin();

                loaded = true;
            }
        }

        protected void CatchInternetException()
        {
            IAlertManager alertManager = DependencyService.Resolve<IAlertManager>();
            alertManager?.SendAlert("Brak internetu", false);
            reloadButton.IsVisible = true;
        }

        private void TryLogin()
        {
            try
            {
                AccountManager.TryLogin();
                reloadButton.IsVisible = false;
            }
            catch (NoInternetException)
            {
                CatchInternetException();
            }
            catch (AggregateException exception) when (exception.InnerExceptions.Count == 1 && exception.InnerException.GetType() == typeof(AuthException))
            {
                //StringBuilder errors = new StringBuilder();
                //foreach (Exception exception2 in exception.InnerExceptions)
                //    for (Exception exception3 = exception2; exception3 != null; exception3 = exception3.InnerException)
                //        errors.AppendLine(exception3.Message);
                //string message =  errors.ToString();

                string message = exception.Message;

                IAlertManager alertManager = DependencyService.Resolve<IAlertManager>();
                alertManager?.SendAlert(message, false);
                //TODO inny tekst na przycisku
                reloadButton.IsVisible = true;
            }
        }

        public void ChangeDesign(bool logged)
        {
            if (logged)
            {
                loggedOutLayout.IsVisible = false;
                loggedInLayout.IsVisible = true;

                labelNameValue.Text = $"{AccountManager.User.given_name} {AccountManager.User.family_name}";
                labelEmailAddressValue.Text = AccountManager.User.email;
            }
            else
            {
                loggedOutLayout.IsVisible = true;
                loggedInLayout.IsVisible = false;
            }
        }

        private void OnReloadInternetClicked(object sender, EventArgs e)
        {
            TryLogin();
        }

        private void OnGoogleLoginClicked(object sender, EventArgs e)
        {
            AccountManager.CreateAuthenticator(true);

            OAuthLoginPresenter presenter = new OAuthLoginPresenter();
            presenter.Login(AccountManager.Authenticator);
        }

        void OnGoogleLogoutClicked(object sender, EventArgs e)
        {
            AccountManager.ClearAccount();

            ChangeDesign(false);
        }
    }
}