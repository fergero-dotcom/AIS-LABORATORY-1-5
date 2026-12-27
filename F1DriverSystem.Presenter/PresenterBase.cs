using System;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Общая часть презентеров: хранит View и показывает в нём ошибки операций.</summary>
    public abstract class PresenterBase<TView> : IDisposable where TView : class, IView
    {
        private bool disposed;

        protected PresenterBase(TView view)
        {
            View = view ?? throw new ArgumentNullException(nameof(view));
        }

        protected TView View { get; private set; }

        /// <summary>Выполняет действие; ошибку базы данных показывает пользователю.</summary>
        protected void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { View.ShowError("Операция не выполнена: " + ex.GetBaseException().Message); }
        }

        /// <summary>Отписывается от событий View и Model.</summary>
        protected abstract void Unsubscribe();

        /// <inheritdoc />
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Unsubscribe();
        }
    }
}
