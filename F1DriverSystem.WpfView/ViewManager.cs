using System;
using System.Collections.Generic;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WpfView
{
    public sealed class ViewManager
    {
        private readonly Dictionary<IDriverEditScreen, ViewBase> editors =
            new Dictionary<IDriverEditScreen, ViewBase>();
        private ViewBase mainView;

        public ViewManager(IViewModelManager viewModels)
        {
            if (viewModels == null) throw new ArgumentNullException(nameof(viewModels));

            viewModels.DriversOpened += ShowDrivers;
            viewModels.EditorOpened += ShowEditor;
            viewModels.EditorClosed += CloseEditor;
        }

        private void ShowDrivers(IDriversScreen viewModel)
        {
            mainView = new DriversWindow();
            mainView.Attach(viewModel);
            mainView.Show();
        }

        private void ShowEditor(IDriverEditScreen viewModel)
        {
            var view = new DriverEditWindow { Owner = mainView };
            view.Attach(viewModel);
            view.Closed += (sender, e) =>
            {
                if (editors.Remove(viewModel)) viewModel.CancelCommand.Execute(null);
            };
            editors.Add(viewModel, view);
            view.ShowDialog();
        }

        private void CloseEditor(IDriverEditScreen viewModel)
        {
            ViewBase view;
            if (!editors.TryGetValue(viewModel, out view)) return;

            editors.Remove(viewModel);
            view.Close();
        }
    }
}
