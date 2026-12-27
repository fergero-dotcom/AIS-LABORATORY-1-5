using System;
using System.Collections.Generic;
using F1DriverSystem.Models;

namespace F1DriverSystem.Core
{
    /// <summary>Описывает операции с результатами этапов.</summary>
    public interface IRaceResultLogic
    {
        /// <summary>Возникает после успешного изменения результатов и очков гонщиков.</summary>
        event EventHandler ResultsChanged;

        /// <summary>Возвращает результаты этапа по возрастанию места.</summary>
        List<RaceResult> GetResults(int raceId);

        /// <summary>Добавляет результат и начисляет гонщику очки одной операцией.</summary>
        ResultStatus AddResult(int raceId, int driverId, int position);

        /// <summary>Меняет место и пересчитывает очки гонщика одной операцией.</summary>
        ResultStatus ChangePosition(int resultId, int position);

        /// <summary>Удаляет результат и снимает начисленные очки одной операцией.</summary>
        ResultStatus DeleteResult(int resultId);
    }
}
