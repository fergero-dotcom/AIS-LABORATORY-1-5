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
    internal static class ViewModelScenarios
    {
        public static void Run(Action<bool, string> check)
        {
            DtoNotifies(check);

            var logic = new Logic(new MemoryUnitOfWork());
            var manager = new ViewModelManager(logic);
            IDriversScreen list = null;
            IDriverEditScreen editor = null;
            int listOpened = 0;
            int editorOpened = 0;
            int editorClosed = 0;
            manager.DriversOpened += screen => { list = screen; listOpened++; };
            manager.EditorOpened += screen => { editor = screen; editorOpened++; };
            manager.EditorClosed += screen =>
            {
                if (screen == editor) editorClosed++;
                editor = null;
            };

            manager.Start();
            manager.Start();
            check(list != null && listOpened == 1, "MVVM manager opens list once");
            check(list.Drivers.Count == 0, "MVVM initial empty load");
            check(!list.EditCommand.CanExecute(null) && !list.DeleteCommand.CanExecute(null),
                "MVVM Edit and Delete disabled without selection");

            int resets = 0;
            list.Drivers.ListChanged += (sender, e) =>
            {
                if (e.ListChangedType == ListChangedType.Reset) resets++;
            };

            list.NewCommand.Execute(null);
            check(editorOpened == 1 && editor != null && editor.Driver.Id == 0,
                "MVVM manager opens editor for new driver");
            Fill(editor, "Шарль Леклер", "Ferrari", "100");
            editor.SaveCommand.Execute(null);
            check(editorClosed == 1 && editor == null, "MVVM Save closes editor");
            check(list.Drivers.Count == 1 && list.Drivers[0].Name == "Шарль Леклер",
                "MVVM Add updates list");
            check(resets > 0, "MVVM BindingList notifies View");

            list.NewCommand.Execute(null);
            Fill(editor, "Джордж Расселл", "Mercedes", "200");
            editor.SaveCommand.Execute(null);

            list.NewCommand.Execute(null);
            Fill(editor, "Ошибка", "Audi", "0");
            foreach (string wrong in new[] { "", "abc", "-1", "1.5" })
            {
                editor.Driver.PointsText = wrong;
                editor.SaveCommand.Execute(null);
                check(editor != null && !string.IsNullOrEmpty(editor.Status) && logic.GetAllDrivers().Count == 2,
                    "MVVM rejects points '" + wrong + "'");
            }
            editor.CancelCommand.Execute(null);
            check(editor == null && editorClosed == 3 && logic.GetAllDrivers().Count == 2,
                "MVVM Cancel closes editor without saving");

            list.SelectedDriver = list.Drivers[0];
            check(list.EditCommand.CanExecute(null), "MVVM Edit enabled with selection");
            list.EditCommand.Execute(null);
            check(editor.Driver.Id == 1 && editor.Driver != list.Drivers[0], "MVVM editor gets its own DTO");
            editor.Driver.PointsText = "150";
            check(list.Drivers[0].PointsText == "100" && logic.FindById(1).Points == 100,
                "MVVM editor does not change list or model before Save");
            editor.SaveCommand.Execute(null);
            check(list.Drivers[0].PointsText == "150" && logic.FindById(1).Points == 150,
                "MVVM Save synchronizes model");

            list.FilterTeam = "ferrari";
            list.FilterCommand.Execute(null);
            check(list.Drivers.Single().Team == "Ferrari", "MVVM Filter");
            list.LoadCommand.Execute(null);
            check(list.Drivers.Count == 2, "MVVM reset filter");

            list.AverageCommand.Execute(null);
            check(list.AveragePoints == 175.0.ToString("F2", CultureInfo.CurrentCulture), "MVVM Average");

            list.SelectedDriver = list.Drivers[0];
            list.DeleteCommand.Execute(null);
            check(list.Drivers.Count == 1 && logic.FindById(1) == null, "MVVM Delete");
            check(list.SelectedDriver == null && list.AveragePoints == "—",
                "MVVM Delete resets selection and average");

            manager.Dispose();
            logic.AddDriver("Макс Ферстаппен", "Red Bull Racing", 300);
            check(list.Drivers.Count == 1, "MVVM Dispose unsubscribes from model");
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

        private static void Fill(IDriverEditScreen editor, string name, string team, string points)
        {
            editor.Driver.Name = name;
            editor.Driver.Team = team;
            editor.Driver.PointsText = points;
        }
    }
}
