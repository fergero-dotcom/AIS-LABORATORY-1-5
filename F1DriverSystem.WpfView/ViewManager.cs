using F1DriverSystem.Shared;

namespace F1DriverSystem.WpfView
{
    public sealed class ViewManager
    {
        public ViewBase CreateView(IDriversScreen screen)
        {
            var window = new DriversWindow();
            window.Attach(screen);
            return window;
        }
    }
}
