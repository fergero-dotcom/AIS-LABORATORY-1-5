using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    public interface IStandingsView : IDialogView
    {
        event EventHandler RefreshRequested;

        void ShowDriverStandings(IReadOnlyList<DriverStandingDto> rows);
        void ShowTeamStandings(IReadOnlyList<TeamStandingDto> rows);
    }
}
