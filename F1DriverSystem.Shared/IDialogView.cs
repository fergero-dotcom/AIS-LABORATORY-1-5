using System;

namespace F1DriverSystem.Shared
{
    /// <summary>Представление, которое открывается отдельным окном поверх текущего.</summary>
    public interface IDialogView : IView, IDisposable
    {
        /// <summary>Показывает окно и ждёт его закрытия.</summary>
        void ShowDialogView();

        /// <summary>Закрывает окно.</summary>
        void CloseView();
    }
}
