using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    /// <summary>Представление карточки результата. Проверкой ввода занимается Presenter.</summary>
    public interface IResultEditView : IDialogView
    {
        event EventHandler SaveRequested;

        string PositionText { get; set; }
        DriverDto SelectedDriver { get; }

        /// <summary>Показывает гонщиков для выбора.</summary>
        /// <param name="drivers">Доступные гонщики.</param>
        /// <param name="canChoose">false, если гонщика менять нельзя.</param>
        void SetDrivers(IReadOnlyList<DriverDto> drivers, bool canChoose);
    }
}
