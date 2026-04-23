using System.Windows;

namespace WpfApp3
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 🟢 Fenêtre principale (billetterie)
            MainWindow main = new MainWindow();
            main.Show();

            // 🔵 Fenêtre scanner
            ScannerWindow scanner = new ScannerWindow();
            scanner.Show();
        }
    }
}