using System.Collections.Generic;
using F1DriverSystem.Models;

namespace F1DriverSystem.DataAccessLayer
{
    public interface IReadOnlyRepository<T> where T : class, IDomainObject
    {
        List<T> ReadAll();

        T ReadById(int id);
    }

    public interface IWriteOnlyRepository<T> where T : class, IDomainObject
    {
        void Add(T entity);

        bool Update(T entity);

        bool Delete(int id);
    }

    public interface IRepository<T> : IReadOnlyRepository<T>, IWriteOnlyRepository<T>
        where T : class, IDomainObject
    {
    }
}
