using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace RPG.DATA
{
    /// <summary>
    /// Database session (unit of work): opens the connection, runs the queries
    /// and tracks the entities it has read or attached (ChangeTracker) until SaveChanges.
    /// A context is meant to live briefly: create it, use it, dispose it (using).
    /// </summary>
    public class RpgDbContext : DbContext
    {
        // No DbSet<T> property: the repositories use context.Set<E>(), which gives the same result.
        // Property equivalent: public DbSet<CharacterEntity> Characters { get; set; }

        #region Configuration
        /// <summary>
        /// Chooses the provider (SQLite) and the database file.
        /// Called by EF Core the first time the context is used.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Absolute path: the database does not depend on the folder the program is started from
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var filePath = Path.Combine(folder, "RpgManager", "rpg.db");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            options.UseSqlite($"Data Source={filePath}")
                   // Shows the SQL really executed. LogLevel.None: silent; LogLevel.Information: every query.
                   .LogTo(Console.WriteLine, LogLevel.None);
        }
        #endregion

        #region Mapping
        /// <summary>
        /// Builds the model (tables, columns, keys, constraints).
        /// Called once per application: the model is then cached by EF Core.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Each repository describes the mapping of its own entity.
            // A new entity => a new line here.
            new JobRepository().OnModelCreating(modelBuilder);
            new RaceRepository().OnModelCreating(modelBuilder);
            new CharacterRepository().OnModelCreating(modelBuilder);
            new PowerRepository().OnModelCreating(modelBuilder);
            new CharacterPowerRepository().OnModelCreating(modelBuilder);
        }
        #endregion
    }
}
