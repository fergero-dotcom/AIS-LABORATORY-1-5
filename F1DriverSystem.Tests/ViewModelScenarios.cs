using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;
using F1DriverSystem.ViewModels;

namespace F1DriverSystem.Tests
{
    /// <summary>Проверяет ViewModel гонщиков без окна и базы данных.</summary>
    internal static class ViewModelScenarios
    {
        /// <summary>Запускает все проверки ViewModel.</summary>
        /// <param name="check">Функция проверки: условие и название.</param>
        public static void Run(Action<bool, string> check)
        {
            DtoNotifies(check);

            var logic = new Logic(new MemoryUnitOfWork());
            var viewModel = new DriversViewModel(logic);
            var changed = new List<string>();
            viewModel.PropertyChanged += (sender, e) => changed.Add(e.PropertyName);
            int resets = 0;
            viewModel.Drivers.ListChanged += (sender, e) =>
            {
                if (e.ListChangedType == ListChangedType.Reset) resets++;
            };

            viewModel.Load();
            check(viewModel.Drivers.Count == 0, "MVVM initial empty load");
            check(!viewModel.EditCommand.CanExecute(null) && !viewModel.DeleteCommand.CanExecute(null),
                "MVVM Edit and Delete disabled without selection");
            check(!viewModel.SaveCommand.CanExecute(null), "MVVM Save disabled without draft");

            Add(viewModel, "Шарль Леклер", "Ferrari", "100");
            check(viewModel.Drivers.Count == 1 && viewModel.Drivers[0].Name == "Шарль Леклер",
                "MVVM Add updates list");
            check(viewModel.Draft == null && changed.Contains("Draft"), "MVVM Save closes draft");
            check(resets > 0, "MVVM BindingList notifies View");
            Add(viewModel, "Джордж Расселл", "Mercedes", "200");

            viewModel.NewCommand.Execute(null);
            viewModel.Draft.Name = "Ошибка";
            viewModel.Draft.Team = "Audi";
            foreach (string wrong in new[] { "", "abc", "-1", "1.5" })
            {
                viewModel.Draft.PointsText = wrong;
                viewModel.SaveCommand.Execute(null);
                check(viewModel.Draft != null && logic.GetAllDrivers().Count == 2,
                    "MVVM rejects points '" + wrong + "'");
            }
            viewModel.CancelCommand.Execute(null);
            check(viewModel.Draft == null, "MVVM Cancel closes draft");

            viewModel.SelectedDriver = viewModel.Drivers[0];
            check(viewModel.EditCommand.CanExecute(null), "MVVM Edit enabled with selection");
            viewModel.EditCommand.Execute(null);
            viewModel.Draft.PointsText = "150";
            check(viewModel.Drivers[0].PointsText == "100" && logic.FindById(1).Points == 100,
                "MVVM draft does not change list or model before Save");
            viewModel.SaveCommand.Execute(null);
            check(viewModel.Drivers[0].PointsText == "150" && logic.FindById(1).Points == 150,
                "MVVM Save synchronizes model");

            viewModel.FilterTeam = "ferrari";
            viewModel.FilterCommand.Execute(null);
            check(viewModel.Drivers.Single().Team == "Ferrari", "MVVM Filter");
            viewModel.LoadCommand.Execute(null);
            check(viewModel.Drivers.Count == 2, "MVVM reset filter");

            viewModel.AverageCommand.Execute(null);
            check(viewModel.AveragePoints == 175.0.ToString("F2", CultureInfo.CurrentCulture), "MVVM Average");

            viewModel.SelectedDriver = viewModel.Drivers[0];
            viewModel.DeleteCommand.Execute(null);
            check(viewModel.Drivers.Count == 1 && logic.FindById(1) == null, "MVVM Delete");
            check(viewModel.SelectedDriver == null && viewModel.AveragePoints == "—",
                "MVVM Delete resets selection and average");

            viewModel.Dispose();
            logic.AddDriver("Макс Ферстаппен", "Red Bull Racing", 300);
            check(viewModel.Drivers.Count == 1, "MVVM Dispose unsubscribes from model");
        }

        private static void DtoNotifies(Action<bool, string> check)
        {
            var dto = new EditableDriverDto(1);
            var changed = new List<string>();
            dto.PropertyChanged += (sender, e) => changed.Add(e.PropertyName);
            dto.Name = "A";
            dto.Name = "A";
            dto.Team = "B";
            dto.PointsText = "1";
            check(changed.SequenceEqual(new[] { "Name", "Team", "PointsText" }),
                "DTO notifies once per change");
        }

        private static void Add(DriversViewModel viewModel, string name, string team, string points)
        {
            viewModel.NewCommand.Execute(null);
            viewModel.Draft.Name = name;
            viewModel.Draft.Team = team;
            viewModel.Draft.PointsText = points;
            viewModel.SaveCommand.Execute(null);
        }
    }
}
