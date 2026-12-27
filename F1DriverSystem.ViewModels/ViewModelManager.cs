using System;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;
using Ninject;

namespace F1DriverSystem.ViewModels
{
    public sealed class ViewModelManager : IDisposable
    {
        private readonly IKernel kernel;
        private DriversViewModel drivers;

        public ViewModelManager()
        {
            kernel = new StandardKernel(new SimpleConfigModule());
        }

        public IDriversScreen GetDriversScreen()
        {
            if (drivers == null)
            {
                drivers = new DriversViewModel(kernel.Get<ILogic>());
                drivers.Load();
            }
            return drivers;
        }

        public void Dispose()
        {
            drivers?.Dispose();
            kernel.Dispose();
        }
    }
}
