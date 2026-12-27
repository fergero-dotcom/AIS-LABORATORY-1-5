using System;

namespace F1DriverSystem.Shared
{
    /// <summary>Представление карточки этапа. Проверкой ввода занимается Presenter.</summary>
    public interface IRaceEditView : IDialogView
    {
        event EventHandler SaveRequested;

        string RaceName { get; set; }
        string Country { get; set; }
        string LapsText { get; set; }
    }
}
