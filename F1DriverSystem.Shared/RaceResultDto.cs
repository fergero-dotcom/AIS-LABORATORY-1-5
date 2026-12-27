namespace F1DriverSystem.Shared
{
    /// <summary>Данные результата этапа для View.</summary>
    public class RaceResultDto
    {
        public int Id { get; set; }
        public int Position { get; set; }
        public int DriverId { get; set; }
        public string Driver { get; set; }
        public string Team { get; set; }
        public int Points { get; set; }
    }
}
