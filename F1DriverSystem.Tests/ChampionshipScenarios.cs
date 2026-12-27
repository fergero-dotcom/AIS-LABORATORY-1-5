using System;
using System.Linq;
using F1DriverSystem.Core;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;
using F1DriverSystem.Presenter;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Tests
{
    /// <summary>Проверки результатов, таблиц чемпионата, отката и экранов лабораторной 4.</summary>
    internal static class ChampionshipScenarios
    {
        public static void RunUnit(Action<bool, string> check)
        {
            Results(new MemoryUnitOfWork(), "Unit", check);
            Rules(check);
            Atomicity(check);
            Standings(check);
            Screens(check);
            DriverCard(check);
        }

        /// <summary>Работает и с памятью, и с настоящей базой; после себя удаляет все записи.</summary>
        public static void Results(ITransactionalUnitOfWork unitOfWork, string label, Action<bool, string> check)
        {
            var drivers = new Logic(unitOfWork);
            var races = new RaceLogic(unitOfWork);
            var results = new RaceResultLogic(unitOfWork, new StandardPointsSystem());
            int events = 0;
            results.ResultsChanged += (sender, e) => events++;
            drivers.AddDriver("Первый", "A", 100);
            drivers.AddDriver("Второй", "B", 50);
            races.AddRace("Гонка", "Страна", 50);
            races.AddRace("Другая", "Страна", 60);

            check(results.AddResult(1, 1, 0) == ResultStatus.InvalidPosition, label + " Result invalid position");
            check(results.AddResult(99, 1, 1) == ResultStatus.RaceNotFound, label + " Result missing race");
            check(results.AddResult(1, 99, 1) == ResultStatus.DriverNotFound, label + " Result missing driver");
            check(events == 0 && results.GetResults(1).Count == 0, label + " Result refusal changes nothing");

            check(results.AddResult(1, 1, 1) == ResultStatus.Success && events == 1, label + " Result Add");
            check(drivers.FindById(1).Points == 125, label + " Result Add awards 25 points");
            check(results.AddResult(1, 1, 2) == ResultStatus.DriverAlreadyInRace, label + " Result duplicate driver");
            check(results.AddResult(1, 2, 1) == ResultStatus.PositionTaken, label + " Result duplicate position");
            check(results.AddResult(1, 2, 11) == ResultStatus.Success && drivers.FindById(2).Points == 50,
                label + " Result outside top ten gives no points");
            check(results.AddResult(2, 2, 1) == ResultStatus.Success && drivers.FindById(2).Points == 75,
                label + " Same position allowed in another race");

            int second = results.GetResults(1).Single(x => x.DriverId == 2).Id;
            check(results.ChangePosition(second, 1) == ResultStatus.PositionTaken, label + " Result move to taken position");
            check(results.ChangePosition(second, 2) == ResultStatus.Success && drivers.FindById(2).Points == 93,
                label + " Result move recalculates points");
            check(results.ChangePosition(999, 5) == ResultStatus.ResultNotFound, label + " Result move missing");
            check(results.GetResults(1).Select(x => x.Position).SequenceEqual(new[] { 1, 2 }), label + " Results ordered");

            check(results.DeleteResult(second) == ResultStatus.Success && drivers.FindById(2).Points == 75,
                label + " Result Delete takes points back");
            check(results.DeleteResult(second) == ResultStatus.ResultNotFound, label + " Result Delete missing");

            check(races.DeleteRace(1) && results.GetResults(1).Count == 0 && drivers.FindById(1).Points == 100,
                label + " Race Delete removes results and points");
            check(drivers.DeleteDriver(2) && results.GetResults(2).Count == 0, label + " Driver Delete removes results");
            check(races.DeleteRace(2) && drivers.DeleteDriver(1), label + " Result cleanup");
        }

        /// <summary>Сбой второй записи в базе должен отменить первую. Нужна пустая база.</summary>
        public static void DatabaseAtomicity(Func<ITransactionalUnitOfWork> create, string label, Action<bool, string> check)
        {
            using (var unitOfWork = create())
            {
                unitOfWork.Drivers.Add(new Driver(1, "Первый", "A", 10));
                unitOfWork.Drivers.Add(new Driver(2, "Второй", "B", 10));
                unitOfWork.Races.Add(new Race(1, "Гонка", "Страна", 10));
                unitOfWork.Save();
                unitOfWork.Results.Add(new RaceResult(1, 1, 1, 1, 25));
                unitOfWork.Save();
            }
            using (var unitOfWork = create())
            {
                bool failed = false;
                try
                {
                    unitOfWork.Drivers.Update(new Driver(2, "Второй", "B", 35));
                    unitOfWork.Results.Add(new RaceResult(2, 1, 2, 1, 25)); // Первое место уже занято.
                    unitOfWork.Save();
                }
                catch (Exception) { failed = true; }
                check(failed, label + " database rejects duplicate position");
            }
            using (var unitOfWork = create())
            {
                check(unitOfWork.Drivers.ReadById(2).Points == 10 && unitOfWork.Results.ReadAll().Count == 1,
                    label + " failed Save rolls back both tables");
                new RaceLogic(unitOfWork).DeleteRace(1);
                foreach (Driver driver in unitOfWork.Drivers.ReadAll()) unitOfWork.Drivers.Delete(driver.Id);
                unitOfWork.Save();
            }
        }

        private static void Rules(Action<bool, string> check)
        {
            var standard = new StandardPointsSystem();
            check(Enumerable.Range(1, 11).Select(standard.GetPoints)
                .SequenceEqual(new[] { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1, 0 }), "Points table");

            var unitOfWork = new MemoryUnitOfWork();
            new Logic(unitOfWork).AddDriver("A", "B", 0);
            new RaceLogic(unitOfWork).AddRace("A", "B", 1);
            var logic = new RaceResultLogic(unitOfWork, new FixedPoints());
            logic.AddResult(1, 1, 7);
            check(unitOfWork.Drivers.ReadById(1).Points == 3, "Points system is replaceable");
        }

        private static void Atomicity(Action<bool, string> check)
        {
            var unitOfWork = new MemoryUnitOfWork();
            new Logic(unitOfWork).AddDriver("A", "B", 10);
            new RaceLogic(unitOfWork).AddRace("A", "B", 1);
            int saves = unitOfWork.SaveCount;
            var broken = new RaceResultLogic(unitOfWork, new StandardPointsSystem(), new BrokenLedger());
            bool failed = false;
            try { broken.AddResult(1, 1, 1); }
            catch (InvalidOperationException) { failed = true; }
            check(failed && unitOfWork.Results.ReadAll().Count == 0 && unitOfWork.SaveCount == saves,
                "UoW failure after first write rolls back result");

            var logic = new RaceResultLogic(unitOfWork, new StandardPointsSystem());
            logic.AddResult(1, 1, 1);
            check(unitOfWork.SaveCount == saves + 1, "UoW result and points use one Save");
        }

        private static void Standings(Action<bool, string> check)
        {
            var calculator = new StandingsCalculator();
            var drivers = new[]
            {
                new Driver(1, "А", "X", 50), new Driver(2, "Б", "Y", 50), new Driver(3, "В", "x", 10)
            };
            var results = new[] { new RaceResult(1, 1, 2, 1, 25), new RaceResult(2, 1, 1, 3, 15) };
            var rows = calculator.BuildDrivers(drivers, results);
            check(rows.Select(x => x.Name).SequenceEqual(new[] { "Б", "А", "В" }) && rows[0].Place == 1,
                "Standings tie is broken by wins");
            check(rows[0].Wins == 1 && rows[1].Podiums == 1 && rows[1].Wins == 0, "Standings wins and podiums");
            var teams = calculator.BuildTeams(drivers, results);
            check(teams.Count == 2 && teams[0].Points == 60 && teams[0].Drivers == 2, "Team standings group without case");
        }

        /// <summary>Проходит весь путь пользователя: главное окно, этапы, карточки, результаты, чемпионат.</summary>
        private static void Screens(Action<bool, string> check)
        {
            var unitOfWork = new MemoryUnitOfWork();
            var drivers = new Logic(unitOfWork);
            var races = new RaceLogic(unitOfWork);
            var results = new RaceResultLogic(unitOfWork, new StandardPointsSystem());
            var standings = new StandingsLogic(unitOfWork.Drivers, unitOfWork.Results, new StandingsCalculator());
            drivers.AddDriver("Первый", "A", 0);
            drivers.AddDriver("Второй", "B", 10);
            var views = new FakeViewFactory();
            var main = new FakeMainView();
            var navigator = new Navigator(views, drivers, races, results, standings);

            using (new MainPresenter(main, drivers, races, results, navigator))
            {
                FakeRaceEditView card = null;
                views.OnRaceEdit = view =>
                {
                    card = view;
                    view.RaceName = "Гонка";
                    view.Country = "Страна";
                    view.LapsText = "abc";
                    view.RaiseSave();
                    check(view.LastError != null && !view.Closed && races.GetAllRaces().Count == 0,
                        "MVP Race card rejects bad laps");
                    view.LapsText = "50";
                    view.RaiseSave();
                    check(view.Closed, "MVP Race card closes after Save");
                };
                views.OnResultEdit = view =>
                {
                    check(view.PositionText == "1" && view.Drivers.Count == 2 && view.CanChoose,
                        "MVP Result card suggests free position and drivers");
                    view.RaiseSave();
                    check(view.Closed, "MVP Result card saves");
                };
                views.OnResults = view =>
                {
                    check(view.Title.Contains("Гонка") && view.Results.Count == 0, "MVP Results screen opens for race");
                    view.RaiseEdit();
                    check(view.LastMessage != null, "MVP Results Edit needs selection");
                    view.RaiseAdd();
                    check(view.Results.Count == 1 && view.Results[0].Driver == "Первый" && view.Results[0].Points == 25,
                        "MVP Results screen refreshes from Model event");
                    check(main.ShownDrivers.Single(x => x.Id == 1).Points == 25, "MVP Main screen shows new points");

                    views.OnResultEdit = edit =>
                    {
                        check(!edit.CanChoose && edit.Drivers.Count == 1, "MVP Result card locks driver on edit");
                        edit.PositionText = "2";
                        edit.RaiseSave();
                    };
                    view.SelectedResult = view.Results[0];
                    view.RaiseEdit();
                    check(view.Results[0].Position == 2 && view.Results[0].Points == 18, "MVP Result edit");
                };
                FakeRacesView list = null;
                views.OnRaces = view =>
                {
                    list = view;
                    view.RaiseResults();
                    check(view.LastMessage != null, "MVP Races needs selection");
                    view.RaiseAdd();
                    check(view.Races.Count == 1, "MVP Races screen refreshes");
                    view.SelectedRace = view.Races[0];
                    view.RaiseResults();
                };
                main.RaiseRaces();
                check(card.Disposed && list.Disposed, "MVP Navigator disposes closed screens");

                views.OnStandings = view =>
                {
                    check(view.Drivers[0].Name == "Первый" && view.Drivers[0].Points == 18 && view.Teams.Count == 2,
                        "MVP Standings screen");
                    drivers.UpdateDriver(2, "Второй", "B", 100);
                    view.RaiseRefresh();
                    check(view.Drivers[0].Name == "Второй", "MVP Standings refresh");
                };
                main.RaiseStandings();

                views.OnRaces = view =>
                {
                    view.SelectedRace = view.Races[0];
                    view.Agree = false;
                    view.RaiseDelete();
                    check(view.Races.Count == 1, "MVP Race Delete can be declined");
                    view.Agree = true;
                    view.RaiseDelete();
                    check(view.Races.Count == 0 && main.ShownDrivers.Single(x => x.Id == 1).Points == 0,
                        "MVP Race Delete takes points back on Main screen");
                };
                main.RaiseRaces();
            }
        }

        /// <summary>Карточка гонщика: проверка ввода, добавление, изменение и закрытие без сохранения.</summary>
        private static void DriverCard(Action<bool, string> check)
        {
            var unitOfWork = new MemoryUnitOfWork();
            var drivers = new Logic(unitOfWork);
            var races = new RaceLogic(unitOfWork);
            var results = new RaceResultLogic(unitOfWork, new StandardPointsSystem());
            var views = new FakeViewFactory();
            var main = new FakeMainView();
            var navigator = new Navigator(views, drivers, races, results,
                new StandingsLogic(unitOfWork.Drivers, unitOfWork.Results, new StandingsCalculator()));

            using (new MainPresenter(main, drivers, races, results, navigator))
            {
                FakeEditDriverView card = null;
                views.OnDriverEdit = view =>
                {
                    card = view;
                    view.RaiseSave();
                    check(view.LastError == "Введите имя гонщика.", "MVP Driver card needs name");
                    view.DriverName = "Первый";
                    view.RaiseSave();
                    check(view.LastError == "Введите команду.", "MVP Driver card needs team");
                    view.TeamName = "A";
                    foreach (string points in new[] { "abc", "-1" })
                    {
                        view.LastError = null;
                        view.PointsText = points;
                        view.RaiseSave();
                        check(view.LastError != null && !view.Closed && drivers.GetAllDrivers().Count == 0,
                            "MVP Driver card rejects points " + points);
                    }
                    view.PointsText = "10";
                    view.RaiseSave();
                    check(view.Closed && main.ShownDrivers.Count == 1, "MVP Driver card adds driver");
                };
                main.RaiseAdd();
                check(card.Disposed, "MVP Driver card is disposed");

                main.SelectedDriver = main.ShownDrivers[0];
                views.OnDriverEdit = view =>
                {
                    check(view.DriverName == "Первый" && view.TeamName == "A" && view.PointsText == "10",
                        "MVP Driver card is filled on edit");
                    view.PointsText = "99";
                };
                main.RaiseEdit();
                check(drivers.FindById(1).Points == 10, "MVP Driver card closed without Save changes nothing");

                views.OnDriverEdit = view =>
                {
                    drivers.DeleteDriver(1);
                    view.RaiseSave();
                    check(view.LastError != null && !view.Closed, "MVP Driver card reports missing driver");
                };
                main.RaiseEdit();

                card = null;
                views.OnDriverEdit = view => card = view;
                main.SelectedDriver = null;
                main.RaiseEdit();
                check(main.LastMessage != null && card == null, "MVP Driver Edit needs selection");
            }
        }

        private sealed class FixedPoints : IPointsSystem
        {
            public int GetPoints(int position) { return 3; }
        }

        private sealed class BrokenLedger : IDriverPointsLedger
        {
            public bool Change(int driverId, int delta) { throw new InvalidOperationException("Сбой записи очков"); }
        }
    }
}
