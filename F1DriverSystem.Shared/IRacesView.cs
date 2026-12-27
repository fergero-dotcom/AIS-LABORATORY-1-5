using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    public interface IRacesView : IDialogView, IConfirmation
    {
        event EventHandler AddRequested;
        event EventHandler EditRequested;
        event EventHandler DeleteRequested;
        event EventHandler ResultsRequested;

        RaceDto SelectedRace { get; }
        void ShowRaces(IReadOnlyList<RaceDto> races);
    }
}
