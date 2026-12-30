using System;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;
using Ninject;

namespace F1DriverSystem.ViewModels
{
    public sealed class ViewModelManager : IViewModelManager, IDisposable
    {
        private readonly IKernel kernel;
        private readonly ILogic logic;
        private DriversViewModel drivers;

        public ViewModelManager()
        {
            kernel = new StandardKernel(new SimpleConfigModule());
            logic = kernel.Get<ILogic>();
        }

        public ViewModelManager(ILogic logic)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
        }

        public event Action<IDriversScreen> DriversOpened;

        public event Action<IDriverEditScreen> EditorOpened;

        public event Action<IDriverEditScreen> EditorClosed;

        public void Start()
        {
            if (drivers != null) return;

            drivers = new DriversViewModel(logic);
            drivers.EditorRequested += OpenEditor;
            drivers.Load();
            DriversOpened?.Invoke(drivers);
        }

        public void Dispose()
        {
            if (drivers != null)
            {
                drivers.EditorRequested -= OpenEditor;
                drivers.Dispose();
            }
            kernel?.Dispose();
        }

        private void OpenEditor(EditableDriverDto driver)
        {
            var editor = new DriverEditViewModel(logic, driver);
            editor.Closed += CloseEditor;
            EditorOpened?.Invoke(editor);
        }

        private void CloseEditor(DriverEditViewModel editor)
        {
            editor.Closed -= CloseEditor;
            EditorClosed?.Invoke(editor);
        }
    }
}
