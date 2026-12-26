using System;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;
using Ninject;

namespace F1DriverSystem.ViewModels
{
    /// <summary>
    /// Создаёт ViewModel, передаёт им бизнес-логику и управляет временем их жизни.
    /// </summary>
    public sealed class ViewModelManager : IDisposable
    {
        private readonly IKernel kernel;
        private DriversViewModel drivers;

        /// <summary>Создаёт контейнер с существующими настройками бизнес-логики.</summary>
        public ViewModelManager()
        {
            kernel = new StandardKernel(new SimpleConfigModule());
        }

        /// <summary>Возвращает ViewModel экрана гонщиков с загруженным списком.</summary>
        public IDriversScreen GetDriversScreen()
        {
            if (drivers == null)
            {
                drivers = new DriversViewModel(kernel.Get<ILogic>());
                drivers.Load();
            }
            return drivers;
        }

        /// <summary>Освобождает ViewModel и контейнер.</summary>
        public void Dispose()
        {
            drivers?.Dispose();
            kernel.Dispose();
        }
    }
}
