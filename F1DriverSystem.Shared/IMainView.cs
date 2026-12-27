using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    public interface IMainView : IView
    {
        event EventHandler LoadDriversRequested;
        event EventHandler AddDriverRequested;
        event EventHandler EditDriverRequested;
        event EventHandler DeleteDriverRequested;
        event EventHandler FilterByTeamRequested;
        event EventHandler ResetFilterRequested;
        event EventHandler CalculateAverageRequested;
        event EventHandler RacesRequested;
        event EventHandler StandingsRequested;

        DriverDto SelectedDriver { get; }

        string FilterTeam { get; }

        void ShowDrivers(IReadOnlyList<DriverDto> drivers);

        void ShowAveragePoints(double average);

        void SetTeams(IReadOnlyList<string> teams);
    }
}
