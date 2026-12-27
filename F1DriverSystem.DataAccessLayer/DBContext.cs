using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.SqlServer;
using F1DriverSystem.Core;
using F1DriverSystem.Models;

namespace F1DriverSystem.DataAccessLayer
{
    public class SqlServerConfiguration : DbConfiguration
    {
        public SqlServerConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
        }
    }

    [DbConfigurationType(typeof(SqlServerConfiguration))]
    public class DBContext : DbContext
    {
        static DBContext()
        {
            Database.SetInitializer<DBContext>(null);
        }

        public DBContext(string connectionString) : base(connectionString) { }

        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Race> Races { get; set; }
        public DbSet<RaceResult> Results { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Driver>().ToTable("Drivers", "dbo").HasKey(x => x.Id);
            modelBuilder.Entity<Driver>().Property(x => x.Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            modelBuilder.Entity<Driver>().Property(x => x.Name).IsRequired().IsMaxLength();
            modelBuilder.Entity<Driver>().Property(x => x.Team).IsRequired().IsMaxLength();

            modelBuilder.Entity<Race>().ToTable("Races", "dbo").HasKey(x => x.Id);
            modelBuilder.Entity<Race>().Property(x => x.Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            modelBuilder.Entity<Race>().Property(x => x.Name).IsRequired().IsMaxLength();
            modelBuilder.Entity<Race>().Property(x => x.Country).IsRequired().IsMaxLength();

            modelBuilder.Entity<RaceResult>().ToTable("RaceResults", "dbo").HasKey(x => x.Id);
            modelBuilder.Entity<RaceResult>().Property(x => x.Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            modelBuilder.Entity<RaceResult>().HasRequired(x => x.Race).WithMany()
                .HasForeignKey(x => x.RaceId).WillCascadeOnDelete(false);
            modelBuilder.Entity<RaceResult>().HasRequired(x => x.Driver).WithMany()
                .HasForeignKey(x => x.DriverId).WillCascadeOnDelete(false);
            base.OnModelCreating(modelBuilder);
        }
    }
}
