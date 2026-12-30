using System;

namespace F1DriverSystem.Shared
{
    public interface IViewModelManager
    {
        event Action<IDriversScreen> DriversOpened;

        event Action<IDriverEditScreen> EditorOpened;

        event Action<IDriverEditScreen> EditorClosed;

        void Start();
    }
}
