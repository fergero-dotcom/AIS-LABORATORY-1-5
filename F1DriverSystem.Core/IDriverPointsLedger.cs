namespace F1DriverSystem.Core
{
    public interface IDriverPointsLedger
    {
        bool Change(int driverId, int delta);
    }
}
