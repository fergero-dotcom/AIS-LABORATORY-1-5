using F1DriverSystem.Shared;

namespace F1DriverSystem.WpfView
{
    /// <summary>
    /// Создаёт окна для уже готовых ViewModel (подход ViewModelFirst).
    /// </summary>
    public sealed class ViewManager
    {
        /// <summary>Создаёт окно гонщиков для переданной ViewModel.</summary>
        /// <param name="screen">Готовая ViewModel экрана гонщиков.</param>
        public ViewBase CreateView(IDriversScreen screen)
        {
            var window = new DriversWindow();
            window.Attach(screen);
            return window;
        }
    }
}
