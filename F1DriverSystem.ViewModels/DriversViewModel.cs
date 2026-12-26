using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;
using Prism.Commands;

namespace F1DriverSystem.ViewModels
{
    /// <summary>
    /// ViewModel экрана гонщиков: хранит DTO для View и вызывает бизнес-логику.
    /// </summary>
    public sealed class DriversViewModel : ViewModelBase, IDriversScreen, IDisposable
    {
        private const string NoAverage = "—";

        private readonly ILogic logic;
        private readonly EventHandler driversChangedHandler;
        private readonly DelegateCommand editCommand;
        private readonly DelegateCommand deleteCommand;
        private readonly DelegateCommand saveCommand;
        private readonly DelegateCommand cancelCommand;

        private EditableDriverDto selectedDriver;
        private EditableDriverDto draft;
        private string filterTeam;
        private string averagePoints = NoAverage;
        private string status;
        private bool listIsActual;

        /// <summary>Создаёт ViewModel и подписывается на изменения модели.</summary>
        /// <param name="logic">Бизнес-логика гонщиков.</param>
        public DriversViewModel(ILogic logic)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));

            LoadCommand = new DelegateCommand(Load);
            FilterCommand = new DelegateCommand(Filter);
            AverageCommand = new DelegateCommand(CalculateAverage);
            NewCommand = new DelegateCommand(StartNew);
            editCommand = new DelegateCommand(StartEdit, () => SelectedDriver != null);
            deleteCommand = new DelegateCommand(Delete, () => SelectedDriver != null);
            saveCommand = new DelegateCommand(Save, () => Draft != null);
            cancelCommand = new DelegateCommand(Cancel, () => Draft != null);

            driversChangedHandler = (sender, e) => OnDriversChanged();
            this.logic.DriversChanged += driversChangedHandler;
        }

        /// <inheritdoc />
        public BindingList<EditableDriverDto> Drivers { get; } = new BindingList<EditableDriverDto>();

        /// <inheritdoc />
        public IReadOnlyList<string> Teams { get; } = new[]
        {
            "Mercedes", "Ferrari", "McLaren", "Red Bull Racing", "Racing Bulls",
            "Alpine", "Haas F1 Team", "Audi", "Williams", "Aston Martin", "Cadillac"
        };

        /// <inheritdoc />
        public EditableDriverDto SelectedDriver
        {
            get { return selectedDriver; }
            set
            {
                if (selectedDriver == value) return;
                selectedDriver = value;
                Notify(nameof(SelectedDriver));
                editCommand.RaiseCanExecuteChanged();
                deleteCommand.RaiseCanExecuteChanged();
            }
        }

        /// <inheritdoc />
        public EditableDriverDto Draft
        {
            get { return draft; }
            private set
            {
                if (draft == value) return;
                draft = value;
                Notify(nameof(Draft));
                saveCommand.RaiseCanExecuteChanged();
                cancelCommand.RaiseCanExecuteChanged();
            }
        }

        /// <inheritdoc />
        public string FilterTeam
        {
            get { return filterTeam; }
            set
            {
                if (filterTeam == value) return;
                filterTeam = value;
                Notify(nameof(FilterTeam));
            }
        }

        /// <inheritdoc />
        public string AveragePoints
        {
            get { return averagePoints; }
            private set
            {
                averagePoints = value;
                Notify(nameof(AveragePoints));
            }
        }

        /// <inheritdoc />
        public string Status
        {
            get { return status; }
            private set
            {
                status = value;
                Notify(nameof(Status));
            }
        }

        /// <inheritdoc />
        public ICommand LoadCommand { get; }

        /// <inheritdoc />
        public ICommand FilterCommand { get; }

        /// <inheritdoc />
        public ICommand AverageCommand { get; }

        /// <inheritdoc />
        public ICommand NewCommand { get; }

        /// <inheritdoc />
        public ICommand EditCommand { get { return editCommand; } }

        /// <inheritdoc />
        public ICommand DeleteCommand { get { return deleteCommand; } }

        /// <inheritdoc />
        public ICommand SaveCommand { get { return saveCommand; } }

        /// <inheritdoc />
        public ICommand CancelCommand { get { return cancelCommand; } }

        /// <summary>Загружает из модели полный список гонщиков.</summary>
        public void Load()
        {
            if (ShowDrivers(logic.GetAllDrivers))
                Status = "Показаны все гонщики: " + Drivers.Count + ".";
        }

        /// <summary>Отписывается от событий модели.</summary>
        public void Dispose()
        {
            logic.DriversChanged -= driversChangedHandler;
        }

        private void Filter()
        {
            string team = FilterTeam;
            if (string.IsNullOrWhiteSpace(team))
            {
                Status = "Выберите или введите название команды.";
                return;
            }

            if (ShowDrivers(() => logic.GetDriversByTeam(team)))
                Status = "Команда «" + team.Trim() + "», гонщиков: " + Drivers.Count + ".";
        }

        private void CalculateAverage()
        {
            try
            {
                AveragePoints = logic.CalculateAveragePoints().ToString("F2", CultureInfo.CurrentCulture);
                Status = "Среднее количество очков рассчитано по всем гонщикам.";
            }
            catch (Exception ex)
            {
                Status = "Не удалось рассчитать среднее: " + ex.Message;
            }
        }

        private void StartNew()
        {
            Draft = new EditableDriverDto(0) { PointsText = "0" };
            Status = "Заполните данные нового гонщика.";
        }

        private void StartEdit()
        {
            try
            {
                Driver driver = logic.FindById(SelectedDriver.Id);
                if (driver == null)
                {
                    Status = "Гонщик не найден. Обновите список.";
                    return;
                }

                Draft = EditableDriverMapper.ToDto(driver);
                Status = "Измените данные и нажмите «Сохранить».";
            }
            catch (Exception ex)
            {
                Status = "Не удалось открыть гонщика: " + ex.Message;
            }
        }

        private void Cancel()
        {
            Draft = null;
            Status = "Изменения отменены.";
        }

        private void Save()
        {
            int points;
            if (string.IsNullOrWhiteSpace(Draft.Name))
            {
                Status = "Введите имя гонщика.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Draft.Team))
            {
                Status = "Введите команду.";
                return;
            }
            if (!EditableDriverMapper.TryGetPoints(Draft, out points))
            {
                Status = "Очки должны быть целым неотрицательным числом.";
                return;
            }

            bool isNew = Draft.Id == 0;
            try
            {
                bool saved = isNew
                    ? logic.AddDriver(Draft.Name, Draft.Team, points)
                    : logic.UpdateDriver(Draft.Id, Draft.Name, Draft.Team, points);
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

            Draft = null;
            ReportChange(isNew ? "Гонщик добавлен." : "Данные гонщика изменены.");
        }

        private void Delete()
        {
            int id = SelectedDriver.Id;
            try
            {
                if (!logic.DeleteDriver(id))
                {
                    Status = "Гонщик не найден. Обновите список.";
                    return;
                }
            }
            catch (Exception ex)
            {
                Status = "Не удалось удалить: " + ex.Message;
                return;
            }

            if (Draft != null && Draft.Id == id) Draft = null;
            ReportChange("Гонщик удалён.");
        }

        private void OnDriversChanged()
        {
            AveragePoints = NoAverage;
            listIsActual = ShowDrivers(logic.GetAllDrivers);
        }

        private void ReportChange(string message)
        {
            Status = listIsActual ? message : message + " Список не обновился, нажмите «Все гонщики».";
        }

        private bool ShowDrivers(Func<List<Driver>> read)
        {
            List<EditableDriverDto> rows;
            try
            {
                rows = read().Select(EditableDriverMapper.ToDto).ToList();
            }
            catch (Exception ex)
            {
                Status = "Не удалось загрузить список: " + ex.Message;
                return false;
            }

            SelectedDriver = null;
            Drivers.RaiseListChangedEvents = false;
            Drivers.Clear();
            foreach (EditableDriverDto row in rows) Drivers.Add(row);
            Drivers.RaiseListChangedEvents = true;
            Drivers.ResetBindings();
            return true;
        }
    }
}
