using System;
using System.ComponentModel;
using System.Windows;

namespace F1DriverSystem.WpfView
{
    public class ViewBase : Window
    {
        public void Attach(INotifyPropertyChanged viewModel)
        {
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }
    }
}
