using F1DriverSystem.Core;

namespace F1DriverSystem.Models
{
    public class RaceResult : IDomainObject
    {
        public int Id { get; set; }
        public int RaceId { get; set; }
        public int DriverId { get; set; }
        public int Position { get; set; }
        public int Points { get; set; }

        public Race Race { get; set; }
        public Driver Driver { get; set; }

        int IDomainObject.ID { get { return Id; } set { Id = value; } }

        public RaceResult() { }

        public RaceResult(int id, int raceId, int driverId, int position, int points)
        {
            Id = id;
            RaceId = raceId;
            DriverId = driverId;
            Position = position;
            Points = points;
        }
    }
}
