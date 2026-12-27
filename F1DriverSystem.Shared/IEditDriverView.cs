using System;

namespace F1DriverSystem.Shared
{
    /// <summary>Представление карточки гонщика. Проверкой ввода занимается Presenter.</summary>
    public interface IEditDriverView : IDialogView
    {
        event EventHandler SaveRequested;

        string DriverName { get; set; }
        string TeamName { get; set; }
        string PointsText { get; set; }
    }
}
