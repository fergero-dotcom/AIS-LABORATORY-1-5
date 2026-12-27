namespace F1DriverSystem.Models
{
    public class Race : IDomainObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public int Laps { get; set; }

        int IDomainObject.ID { get { return Id; } set { Id = value; } }

        public Race() { }

        public Race(int id, string name, string country, int laps)
        {
            Id = id;
            Name = name;
            Country = country;
            Laps = laps;
        }
    }
}
