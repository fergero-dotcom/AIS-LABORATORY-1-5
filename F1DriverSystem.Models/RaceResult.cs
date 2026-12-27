using F1DriverSystem.Core;

namespace F1DriverSystem.Models
{
    /// <summary>
    /// Результат гонщика на этапе: связывает Driver и Race. Реализует контракт IDomainObject.
    /// </summary>
    public class RaceResult : IDomainObject
    {
        /// <summary>Идентификатор результата. Значение должно быть положительным.</summary>
        public int Id { get; set; }
        /// <summary>Идентификатор этапа.</summary>
        public int RaceId { get; set; }
        /// <summary>Идентификатор гонщика.</summary>
        public int DriverId { get; set; }
        /// <summary>Место на финише, начиная с 1.</summary>
        public int Position { get; set; }
        /// <summary>Очки, начисленные гонщику за это место.</summary>
        public int Points { get; set; }

        /// <summary>Этап. Нужен Entity Framework для связи; при чтении через репозиторий не заполняется.</summary>
        public Race Race { get; set; }
        /// <summary>Гонщик. Нужен Entity Framework для связи; при чтении через репозиторий не заполняется.</summary>
        public Driver Driver { get; set; }

        /// <summary>Реализация контракта IDomainObject: идентификатор сущности.</summary>
        int IDomainObject.ID { get { return Id; } set { Id = value; } }

        /// <summary>Создаёт пустой результат. Используется ORM.</summary>
        public RaceResult() { }

        /// <summary>Создаёт результат с заполненными данными.</summary>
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
