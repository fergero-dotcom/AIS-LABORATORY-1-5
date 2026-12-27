namespace F1DriverSystem.Core
{
    public class DriverStanding
    {
        public int Place { get; set; }
        public string Name { get; set; }
        public string Team { get; set; }
        public int Points { get; set; }
        public int Wins { get; set; }
        public int Podiums { get; set; }
    }

    public class TeamStanding
    {
        public int Place { get; set; }
        public string Team { get; set; }
        public int Drivers { get; set; }
        public int Points { get; set; }
        public int Wins { get; set; }
    }
}
