using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    /// <summary>Представление таблиц чемпионата.</summary>
    public interface IStandingsView : IDialogView
    {
        event EventHandler RefreshRequested;

        void ShowDriverStandings(IReadOnlyList<DriverStandingDto> rows);
        void ShowTeamStandings(IReadOnlyList<TeamStandingDto> rows);
    }
}
