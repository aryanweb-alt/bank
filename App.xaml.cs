using System.Windows;
using System.Windows.Threading;

namespace PatpediApp
{
    public partial class App : Application
    {
        public App()
        {
            // Catch ALL unhandled exceptions — prevents silent window close
            DispatcherUnhandledException += (s, e) =>
            {
                MessageBox.Show(
                    $"An error occurred:\n\n{e.Exception.Message}\n\nThe application will continue.",
                    "PatpediApp Error", MessageBoxButton.OK, MessageBoxImage.Error);
                e.Handled = true; // Prevents app from closing
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                MessageBox.Show(
                    $"Critical error:\n\n{e.ExceptionObject}",
                    "PatpediApp Critical Error", MessageBoxButton.OK, MessageBoxImage.Error);
            };
        }
    }
}
