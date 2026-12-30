using System;
using System.Collections.Generic;
using System.Windows.Input;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;
using Prism.Commands;

namespace F1DriverSystem.ViewModels
{
    public sealed class DriverEditViewModel : ViewModelBase, IDriverEditScreen
    {
        private readonly ILogic logic;
        private string status;

        public DriverEditViewModel(ILogic logic, EditableDriverDto driver)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
            Driver = driver ?? throw new ArgumentNullException(nameof(driver));

            SaveCommand = new DelegateCommand(Save);
            CancelCommand = new DelegateCommand(Close);
        }

        public event Action<DriverEditViewModel> Closed;

        public string Title
        {
            get { return Driver.Id == 0 ? "Новый гонщик" : "Изменение гонщика"; }
        }

        public EditableDriverDto Driver { get; }

        public IReadOnlyList<string> Teams { get { return TeamList.All; } }

        public string Status
        {
            get { return status; }
            private set
            {
                status = value;
                Notify(nameof(Status));
            }
        }

        public ICommand SaveCommand { get; }

        public ICommand CancelCommand { get; }

        private void Save()
        {
            int points;
            if (string.IsNullOrWhiteSpace(Driver.Name))
            {
                Status = "Введите имя гонщика.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Driver.Team))
            {
                Status = "Введите команду.";
                return;
            }
            if (!EditableDriverMapper.TryGetPoints(Driver, out points))
            {
                Status = "Очки должны быть целым неотрицательным числом.";
                return;
            }

            try
            {
                bool saved = Driver.Id == 0
                    ? logic.AddDriver(Driver.Name, Driver.Team, points)
                    : logic.UpdateDriver(Driver.Id, Driver.Name, Driver.Team, points);
                if (!saved)
                {
                    Status = "Не удалось сохранить: проверьте данные и наличие гонщика в списке.";
                    return;
                }
            }
            catch (Exception ex)
            {
                Status = "Не удалось сохранить: " + ex.Message;
                return;
            }

            Close();
        }

        private void Close()
        {
            Closed?.Invoke(this);
        }
    }
}
