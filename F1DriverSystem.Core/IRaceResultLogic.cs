using System;
using System.Collections.Generic;
using F1DriverSystem.Models;

namespace F1DriverSystem.Core
{
    public interface IRaceResultLogic
    {
        event EventHandler ResultsChanged;

        List<RaceResult> GetResults(int raceId);

        ResultStatus AddResult(int raceId, int driverId, int position);

        ResultStatus ChangePosition(int resultId, int position);

        ResultStatus DeleteResult(int resultId);
    }
}
