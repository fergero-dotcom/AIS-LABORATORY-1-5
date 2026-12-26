using System.ComponentModel;

namespace F1DriverSystem.ViewModels
{
    /// <summary>
    /// Базовый класс ViewModel: сообщает представлению об изменении свойств.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>Возникает после изменения свойства ViewModel.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Уведомляет подписчиков об изменении свойства.</summary>
        /// <param name="propertyName">Имя изменённого свойства.</param>
        protected void Notify(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
