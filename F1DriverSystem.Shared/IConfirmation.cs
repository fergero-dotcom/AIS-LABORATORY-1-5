namespace F1DriverSystem.Shared
{
    /// <summary>Возможность запросить подтверждение у пользователя.</summary>
    public interface IConfirmation
    {
        /// <summary>Возвращает true, если пользователь согласился.</summary>
        bool Confirm(string question);
    }
}
