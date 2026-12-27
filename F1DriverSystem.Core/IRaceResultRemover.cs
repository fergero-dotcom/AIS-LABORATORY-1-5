namespace F1DriverSystem.Core
{
    public interface IRaceResultRemover
    {
        void RemoveByRace(int raceId);

        void RemoveByDriver(int driverId);
    }
}
