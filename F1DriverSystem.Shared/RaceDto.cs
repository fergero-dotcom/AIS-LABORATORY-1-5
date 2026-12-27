namespace F1DriverSystem.Shared
{
    /// <summary>Данные этапа для View.</summary>
    public class RaceDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public int Laps { get; set; }
    }
}
