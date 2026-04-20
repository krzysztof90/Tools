using System;

namespace Tools
{
    public abstract class ServiceManager<C>: IDisposable where C : IDisposable
    {
        private bool logged;
        public bool Logged
        {
            get => logged; 
            set
            {
                logged = value;
                if (!logged)
                    LoggedOff();
                OnLogged?.Invoke();
            }
        }

        public event Action OnLogged;

        protected C Client;

        protected abstract C CreateClient();
        protected abstract bool LogoutMain();

        public ServiceManager()
        {
            logged = false;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            DisposeElements();
        }

        protected virtual void DisposeElements()
        {
            Client?.Dispose();
        }

        protected virtual void InitClient()
        {
            Client = CreateClient();
        }

        protected bool SetLogged(bool logged)
        {
            Logged = logged;
            return Logged;
        }

        public bool Logout()
        {
            bool logout = LogoutMain();

            Logged = !logout;
            return logout;
        }

        protected virtual void LoggedOff()
        {
            DisposeElements();
        }
    }
}
