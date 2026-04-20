namespace ToolsXamarin
{
    //IAlertManager alertManager= DependencyService.Resolve<IAlertManager>();
    public interface IAlertManager
    {
        void SendAlert(string title, bool longDuration);
    }
}
