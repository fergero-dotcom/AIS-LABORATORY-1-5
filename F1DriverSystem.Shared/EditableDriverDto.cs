using System.ComponentModel;

namespace F1DriverSystem.Shared
{
    /// <summary>
    /// DTO гонщика для WPF: уведомляет представление об изменении своих полей.
    /// </summary>
    public sealed class EditableDriverDto : INotifyPropertyChanged
    {
        private string name;
        private string team;
        private string pointsText;

        /// <summary>Возникает после изменения свойства DTO.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Создаёт DTO гонщика.</summary>
        /// <param name="id">Идентификатор записи; 0 для нового гонщика.</param>
        public EditableDriverDto(int id)
        {
            Id = id;
        }

        /// <summary>Идентификатор записи; 0 для нового гонщика.</summary>
        public int Id { get; }

        /// <summary>Имя гонщика.</summary>
        public string Name
        {
            get { return name; }
            set { SetText(ref name, value, nameof(Name)); }
        }

        /// <summary>Название команды.</summary>
        public string Team
        {
            get { return team; }
            set { SetText(ref team, value, nameof(Team)); }
        }

        /// <summary>Очки в виде текста: поле ввода может содержать незавершённое число.</summary>
        public string PointsText
        {
            get { return pointsText; }
            set { SetText(ref pointsText, value, nameof(PointsText)); }
        }

        private void SetText(ref string field, string value, string propertyName)
        {
            if (field == value) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
