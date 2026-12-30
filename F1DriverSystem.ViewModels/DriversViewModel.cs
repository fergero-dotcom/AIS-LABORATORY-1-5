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
    public sealed class DriversViewModel : ViewModelBase, IDriversScreen, IDisposable
    {
        private const string NoAverage = "—";

        private readonly ILogic logic;
        private readonly EventHandler driversChangedHandler;
        private readonly DelegateCommand editCommand;
        private readonly DelegateCommand deleteCommand;

        private EditableDriverDto selectedDriver;
        private string filterTeam;
        private string averagePoints = NoAverage;
        private string status;

        public DriversViewModel(ILogic logic)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));

            LoadCommand = new DelegateCommand(Load);
            FilterCommand = new DelegateCommand(Filter);
            AverageCommand = new DelegateCommand(CalculateAverage);
            NewCommand = new DelegateCommand(RequestNew);
            editCommand = new DelegateCommand(RequestEdit, () => SelectedDriver != null);
            deleteCommand = new DelegateCommand(Delete, () => SelectedDriver != null);

            driversChangedHandler = (sender, e) => OnDriversChanged();
            this.logic.DriversChanged += driversChangedHandler;
        }

        public event Action<EditableDriverDto> EditorRequested;

        public BindingList<EditableDriverDto> Drivers { get; } = new BindingList<EditableDriverDto>();

        public IReadOnlyList<string> Teams { get { return TeamList.All; } }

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

        public string AveragePoints
        {
            get { return averagePoints; }
            private set
            {
                averagePoints = value;
                Notify(nameof(AveragePoints));
            }
        }

        public string Status
        {
            get { return status; }
            private set
            {
                status = value;
                Notify(nameof(Status));
            }
        }

        public ICommand LoadCommand { get; }

        public ICommand FilterCommand { get; }

        public ICommand AverageCommand { get; }

        public ICommand NewCommand { get; }

        public ICommand EditCommand { get { return editCommand; } }

        public ICommand DeleteCommand { get { return deleteCommand; } }

        public void Load()
        {
            if (ShowDrivers(logic.GetAllDrivers))
                Status = "Показаны все гонщики: " + Drivers.Count + ".";
        }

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

        private void RequestNew()
        {
            EditorRequested?.Invoke(new EditableDriverDto(0) { PointsText = "0" });
        }

        private void RequestEdit()
        {
            Driver driver;
            try
            {
                driver = logic.FindById(SelectedDriver.Id);
            }
            catch (Exception ex)
            {
                Status = "Не удалось открыть гонщика: " + ex.Message;
                return;
            }

            if (driver == null)
            {
                Status = "Гонщик не найден. Обновите список.";
                return;
            }

            EditorRequested?.Invoke(EditableDriverMapper.ToDto(driver));
        }

        private void Delete()
        {
            try
            {
                if (!logic.DeleteDriver(SelectedDriver.Id))
                    Status = "Гонщик не найден. Обновите список.";
            }
            catch (Exception ex)
            {
                Status = "Не удалось удалить: " + ex.Message;
            }
        }

        private void OnDriversChanged()
        {
            AveragePoints = NoAverage;
            if (ShowDrivers(logic.GetAllDrivers))
                Status = "Изменения сохранены. Гонщиков в списке: " + Drivers.Count + ".";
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
