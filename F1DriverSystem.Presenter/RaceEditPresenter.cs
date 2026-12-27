using System;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Presenter карточки этапа: проверяет ввод, добавляет или изменяет этап.</summary>
    public sealed class RaceEditPresenter : PresenterBase<IRaceEditView>
    {
        private readonly IRaceLogic logic;
        private readonly int raceId;

        /// <param name="race">Изменяемый этап или null для нового.</param>
        public RaceEditPresenter(IRaceEditView view, IRaceLogic logic, RaceDto race) : base(view)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
            if (race != null)
            {
                raceId = race.Id;
                View.RaceName = race.Name;
                View.Country = race.Country;
                View.LapsText = race.Laps.ToString();
            }
            View.SaveRequested += OnSave;
        }

        private void OnSave(object sender, EventArgs e)
        {
            int laps;
            if (string.IsNullOrWhiteSpace(View.RaceName)) { View.ShowError("Введите название этапа."); return; }
            if (string.IsNullOrWhiteSpace(View.Country)) { View.ShowError("Введите страну."); return; }
            if (!int.TryParse(View.LapsText, out laps) || laps <= 0)
            {
                View.ShowError("Количество кругов должно быть целым числом больше нуля.");
                return;
            }

            Run(() =>
            {
                bool saved = raceId == 0
                    ? logic.AddRace(View.RaceName, View.Country, laps)
                    : logic.UpdateRace(raceId, View.RaceName, View.Country, laps);
                if (saved) View.CloseView();
                else View.ShowError("Не удалось сохранить этап.");
            });
        }

        protected override void Unsubscribe() { View.SaveRequested -= OnSave; }
    }
}
