using System;
using System.ComponentModel;
using System.Windows;

namespace F1DriverSystem.WpfView
{
    /// <summary>Базовый класс окон WPF.</summary>
    public class ViewBase : Window
    {
        /// <summary>Подключает к окну готовую ViewModel.</summary>
        /// <param name="viewModel">ViewModel, к которой привязана разметка окна.</param>
        public void Attach(INotifyPropertyChanged viewModel)
        {
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }
    }
}
