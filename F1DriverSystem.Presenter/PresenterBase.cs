using System;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    public abstract class PresenterBase<TView> : IDisposable where TView : class, IView
    {
        private bool disposed;

        protected PresenterBase(TView view)
        {
            View = view ?? throw new ArgumentNullException(nameof(view));
        }

        protected TView View { get; private set; }

        protected void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { View.ShowError("Операция не выполнена: " + ex.GetBaseException().Message); }
        }

        protected abstract void Unsubscribe();

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Unsubscribe();
        }
    }
}
