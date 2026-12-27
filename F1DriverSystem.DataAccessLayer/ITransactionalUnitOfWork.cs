namespace F1DriverSystem.DataAccessLayer
{
    public interface ITransactionalUnitOfWork : IUnitOfWork
    {
        void Rollback();
    }
}
