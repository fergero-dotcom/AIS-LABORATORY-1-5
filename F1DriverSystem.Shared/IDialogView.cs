using System;

namespace F1DriverSystem.Shared
{
    public interface IDialogView : IView, IDisposable
    {
        void ShowDialogView();

        void CloseView();
    }
}
