using System.Windows;

namespace Zidimi.Uninstaller
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _ = LanguageManager.Instance;
        }
    }
}
