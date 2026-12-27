using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    /// <summary>Представление результатов одного этапа.</summary>
    public interface IResultsView : IDialogView, IConfirmation
    {
        event EventHandler AddRequested;
        event EventHandler EditRequested;
        event EventHandler DeleteRequested;

        RaceResultDto SelectedResult { get; }
        void SetRaceTitle(string title);
        void ShowResults(IReadOnlyList<RaceResultDto> results);
    }
}
