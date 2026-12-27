using F1DriverSystem.Models;
namespace F1DriverSystem.Core
{
    public class Driver : IDomainObject
    {
        public int Id { get; set; }

        int IDomainObject.ID { get { return Id; } set { Id = value; } }
        public string Name { get; set; }
        public string Team { get; set; }
        public int Points { get; set; }

        public Driver() { }

        public Driver(int id, string name, string team, int points)
        {
            Id = id;
            Name = name;
            Team = team;
            Points = points;
        }
    }
}
