using System;
using System.Windows;
using F1DriverSystem.Shared;
using F1DriverSystem.ViewModels;
using F1DriverSystem.WpfView;

namespace F1DriverSystem.WpfLauncher
{
    /// <summary>
    /// Точка входа WPF: сначала создаётся ViewModel, затем окно для неё.
    /// </summary>
    public partial class App : Application
    {
        private ViewModelManager viewModels;

        /// <inheritdoc />
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                viewModels = new ViewModelManager();
                IDriversScreen screen = viewModels.GetDriversScreen();

                MainWindow = new ViewManager().CreateView(screen);
                MainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Ошибка запуска",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        /// <inheritdoc />
        protected override void OnExit(ExitEventArgs e)
        {
            viewModels?.Dispose();
            base.OnExit(e);
        }
    }
}
