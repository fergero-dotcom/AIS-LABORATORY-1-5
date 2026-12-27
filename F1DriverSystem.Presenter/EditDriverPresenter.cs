using System;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Presenter карточки гонщика: проверяет ввод, добавляет или изменяет гонщика.</summary>
    public sealed class EditDriverPresenter : PresenterBase<IEditDriverView>
    {
        private readonly ILogic logic;
        private readonly int driverId;

        /// <param name="driver">Изменяемый гонщик или null для нового.</param>
        public EditDriverPresenter(IEditDriverView view, ILogic logic, DriverDto driver) : base(view)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
            if (driver != null)
            {
                driverId = driver.Id;
                View.DriverName = driver.Name;
                View.TeamName = driver.Team;
                View.PointsText = driver.Points.ToString();
            }
            View.SaveRequested += OnSave;
        }

        private void OnSave(object sender, EventArgs e)
        {
            int points;
            if (string.IsNullOrWhiteSpace(View.DriverName)) { View.ShowError("Введите имя гонщика."); return; }
            if (string.IsNullOrWhiteSpace(View.TeamName)) { View.ShowError("Введите команду."); return; }
            if (!int.TryParse(View.PointsText, out points) || points < 0)
            {
                View.ShowError("Очки должны быть целым неотрицательным числом.");
                return;
            }

            Run(() =>
            {
                bool saved = driverId == 0
                    ? logic.AddDriver(View.DriverName, View.TeamName, points)
                    : logic.UpdateDriver(driverId, View.DriverName, View.TeamName, points);
                if (saved) View.CloseView();
                else View.ShowError("Не удалось сохранить гонщика.");
            });
        }

        protected override void Unsubscribe() { View.SaveRequested -= OnSave; }
    }
}
