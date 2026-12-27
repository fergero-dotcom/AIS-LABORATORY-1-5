using System;

namespace F1DriverSystem.Core
{
    public class StandardPointsSystem : IPointsSystem
    {
        private static readonly int[] Points = { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 };

        public int GetPoints(int position)
        {
            if (position < 1) throw new ArgumentOutOfRangeException(nameof(position), "Место должно быть положительным.");
            return position <= Points.Length ? Points[position - 1] : 0;
        }
    }
}
