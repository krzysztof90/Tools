namespace ToolsXamarin
{
    //INotificationManager notificationManager = DependencyService.Resolve<INotificationManager>();
    public interface INotificationManager
    {
        void SendNotification(string title, string message);
    }
}
