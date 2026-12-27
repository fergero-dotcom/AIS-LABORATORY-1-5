namespace F1DriverSystem.Shared
{
    public class DriverDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Team { get; set; }
        public int Points { get; set; }

        public DriverDto() { }

        public DriverDto(int id, string name, string team, int points)
        {
            Id = id;
            Name = name;
            Team = team;
            Points = points;
        }
    }
}
