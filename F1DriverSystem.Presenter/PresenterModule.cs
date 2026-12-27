using System;
using F1DriverSystem.Shared;
using Ninject.Modules;

namespace F1DriverSystem.Presenter
{
    /// <summary>
    /// Регистрирует представление и презентер в Ninject-контейнере.
    /// </summary>
    public sealed class PresenterModule : NinjectModule
    {
        private readonly IMainView mainView;
        private readonly IViewFactory viewFactory;

        public PresenterModule(IMainView mainView, IViewFactory viewFactory)
        {
            this.viewFactory = viewFactory ?? throw new ArgumentNullException(nameof(viewFactory));
            this.mainView = mainView ?? throw new ArgumentNullException(nameof(mainView));
        }

        public override void Load()
        {
            Bind<IMainView>().ToConstant(mainView);
            Bind<IViewFactory>().ToConstant(viewFactory);
            Bind<INavigator>().To<Navigator>().InSingletonScope();
            Bind<MainPresenter>().ToSelf().InSingletonScope();
        }
    }
}
