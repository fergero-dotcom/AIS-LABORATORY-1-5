using System;
using System.Data;
using System.Data.SqlClient;
using F1DriverSystem.Core;
using F1DriverSystem.Models;

namespace F1DriverSystem.DataAccessLayer
{
    internal sealed class DapperSession : IDisposable
    {
        private readonly SqlConnection connection;
        private SqlTransaction transaction;
        private bool disposed;
        private bool faulted;

        public DapperSession(string connectionString) { connection = new SqlConnection(connectionString); }
        public bool HasTransaction { get { return transaction != null; } }

        private void EnsureAvailable()
        {
            if (disposed) throw new ObjectDisposedException(nameof(DapperSession));
            if (faulted) throw new InvalidOperationException("Сессия повреждена после ошибки отката. Создайте новую единицу работы.");
        }

        public TResult Run<TResult>(Func<IDbConnection, IDbTransaction, TResult> work, bool write)
        {
            EnsureAvailable();
            bool started = false;
            try
            {
                if (connection.State != ConnectionState.Open) connection.Open();
                if (write && transaction == null)
                {
                    transaction = connection.BeginTransaction();
                    started = true;
                }
                TResult result = work(connection, transaction);
                if (started && result is bool && !(bool)(object)result) Rollback();
                return result;
            }
            catch
            {
                try { Rollback(); } catch { }
                throw;
            }
        }

        public void Commit()
        {
            EnsureAvailable();
            if (transaction == null) return;
            try { transaction.Commit(); }
            catch
            {
                try { Rollback(); } catch { }
                throw;
            }
            finally
            {
                if (transaction != null)
                {
                    transaction.Dispose();
                    transaction = null;
                }
            }
        }

        public void Rollback()
        {
            EnsureAvailable();
            if (transaction == null) return;
            SqlTransaction pending = transaction;
            transaction = null;
            try
            {
                if (pending.Connection != null) pending.Rollback();
            }
            catch
            {
                faulted = true;
                connection.Close();
                throw;
            }
            finally { pending.Dispose(); }
        }

        public void Dispose()
        {
            if (disposed) return;
            try { if (!faulted) Rollback(); }
            finally
            {
                disposed = true;
                connection.Dispose();
            }
        }
    }

    public sealed class DapperUnitOfWork : ITransactionalUnitOfWork
    {
        private readonly DapperSession session;

        public DapperUnitOfWork(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Строка подключения не задана.", nameof(connectionString));
            DatabaseInitializer.EnsureCreated(connectionString);
            session = new DapperSession(connectionString);
            Drivers = new DapperRepository<Driver>(session);
            Races = new DapperRepository<Race>(session);
            Results = new DapperRepository<RaceResult>(session);
        }

        public IRepository<Driver> Drivers { get; private set; }
        public IRepository<Race> Races { get; private set; }
        public IRepository<RaceResult> Results { get; private set; }
        public bool HasActiveTransaction { get { return session.HasTransaction; } }
        public void Save() { session.Commit(); }
        public void Rollback() { session.Rollback(); }
        public void Dispose() { session.Dispose(); }
    }
}
