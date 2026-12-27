using System.ComponentModel;

namespace F1DriverSystem.Shared
{
    public sealed class EditableDriverDto : INotifyPropertyChanged
    {
        private string name;
        private string team;
        private string pointsText;

        public event PropertyChangedEventHandler PropertyChanged;

        public EditableDriverDto(int id)
        {
            Id = id;
        }

        public int Id { get; }

        public string Name
        {
            get { return name; }
            set { SetText(ref name, value, nameof(Name)); }
        }

        public string Team
        {
            get { return team; }
            set { SetText(ref team, value, nameof(Team)); }
        }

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
