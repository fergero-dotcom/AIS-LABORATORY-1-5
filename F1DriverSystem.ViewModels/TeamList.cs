using System.Collections.Generic;

namespace F1DriverSystem.ViewModels
{
    internal static class TeamList
    {
        public static readonly IReadOnlyList<string> All = new[]
        {
            "Mercedes", "Ferrari", "McLaren", "Red Bull Racing", "Racing Bulls",
            "Alpine", "Haas F1 Team", "Audi", "Williams", "Aston Martin", "Cadillac"
        };
    }
}
