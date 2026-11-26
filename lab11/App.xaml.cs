using System.Windows;

namespace Lab11
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            new UserRepository().EnsureSeedUsers();
            if (new LoginWindow().ShowDialog() == true)
            {
                ShutdownMode = ShutdownMode.OnMainWindowClose;
                MainWindow = new MainWindow();
                MainWindow.Show();
            }
            else Shutdown();
        }
    }
}