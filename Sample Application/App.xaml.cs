using System.Windows;
using VirtualDataGridWPF.Themes;

namespace Sample_Application
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            FastGridThemeManager.EnsureDefaultTheme();
        }
    }
}
