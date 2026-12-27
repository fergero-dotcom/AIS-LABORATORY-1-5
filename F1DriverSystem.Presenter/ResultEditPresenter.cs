using System;
using System.Collections.Generic;
using System.Linq;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Presenter карточки результата: добавляет результат или меняет место.</summary>
    public sealed class ResultEditPresenter : PresenterBase<IResultEditView>
    {
        private readonly IRaceResultLogic logic;
        private readonly ILogic driverLogic;
        private readonly int raceId;
        private readonly RaceResultDto result;

        /// <param name="result">Изменяемый результат или null для нового.</param>
        public ResultEditPresenter(IResultEditView view, IRaceResultLogic logic, ILogic driverLogic,
            int raceId, RaceResultDto result) : base(view)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
            this.driverLogic = driverLogic ?? throw new ArgumentNullException(nameof(driverLogic));
            this.raceId = raceId;
            this.result = result;
            View.SaveRequested += OnSave;
            Run(Fill);
        }

        private void Fill()
        {
            List<DriverDto> drivers = DriverMapper.ToDtoList(driverLogic.GetAllDrivers());
            if (result != null)
            {
                View.SetDrivers(drivers.Where(x => x.Id == result.DriverId).ToList(), false);
                View.PositionText = result.Position.ToString();
                return;
            }

            // Предлагаем гонщиков без результата и первое свободное место.
            var existing = logic.GetResults(raceId);
            int position = 1;
            while (existing.Any(x => x.Position == position)) position++;
            View.SetDrivers(drivers.Where(x => existing.All(r => r.DriverId != x.Id)).ToList(), true);
            View.PositionText = position.ToString();
        }

        private void OnSave(object sender, EventArgs e)
        {
            int position;
            if (!int.TryParse(View.PositionText, out position))
            {
                View.ShowError(ResultMessages.For(ResultStatus.InvalidPosition));
                return;
            }
            DriverDto driver = View.SelectedDriver;
            if (driver == null) { View.ShowError("Выберите гонщика."); return; }

            Run(() =>
            {
                ResultStatus status = result == null
                    ? logic.AddResult(raceId, driver.Id, position)
                    : logic.ChangePosition(result.Id, position);
                if (status == ResultStatus.Success) View.CloseView();
                else View.ShowError(ResultMessages.For(status));
            });
        }

        protected override void Unsubscribe() { View.SaveRequested -= OnSave; }
    }
}
