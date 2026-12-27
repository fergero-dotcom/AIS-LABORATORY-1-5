namespace F1DriverSystem.Core
{
    /// <summary>Строка личного зачёта.</summary>
    public class DriverStanding
    {
        /// <summary>Место в чемпионате.</summary>
        public int Place { get; set; }
        /// <summary>Имя гонщика.</summary>
        public string Name { get; set; }
        /// <summary>Название команды.</summary>
        public string Team { get; set; }
        /// <summary>Сумма очков.</summary>
        public int Points { get; set; }
        /// <summary>Победы среди внесённых результатов.</summary>
        public int Wins { get; set; }
        /// <summary>Попадания в тройку среди внесённых результатов.</summary>
        public int Podiums { get; set; }
    }

    /// <summary>Строка командного зачёта.</summary>
    public class TeamStanding
    {
        /// <summary>Место в чемпионате.</summary>
        public int Place { get; set; }
        /// <summary>Название команды.</summary>
        public string Team { get; set; }
        /// <summary>Число гонщиков команды.</summary>
        public int Drivers { get; set; }
        /// <summary>Сумма очков гонщиков.</summary>
        public int Points { get; set; }
        /// <summary>Победы среди внесённых результатов.</summary>
        public int Wins { get; set; }
    }
}
