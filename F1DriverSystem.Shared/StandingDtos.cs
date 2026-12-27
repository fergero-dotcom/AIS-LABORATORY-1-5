namespace F1DriverSystem.Shared
{
    /// <summary>Строка личного зачёта для View.</summary>
    public class DriverStandingDto
    {
        public int Place { get; set; }
        public string Name { get; set; }
        public string Team { get; set; }
        public int Points { get; set; }
        public int Wins { get; set; }
        public int Podiums { get; set; }
    }

    /// <summary>Строка командного зачёта для View.</summary>
    public class TeamStandingDto
    {
        public int Place { get; set; }
        public string Team { get; set; }
        public int Drivers { get; set; }
        public int Points { get; set; }
        public int Wins { get; set; }
    }
}
