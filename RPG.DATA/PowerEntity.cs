using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RPG.DATA
{
    /// <summary>
    /// Power that characters can own (reference data).
    /// Many-to-many relationship with CharacterEntity, through the CharacterPowerEntity join entity.
    /// </summary>
    // Table name T_POWER comes from the DbRepository<E> convention
    // Annotation equivalent: [Table("T_POWER")]
    // Annotation equivalent for the unique index: [Index(nameof(Name), IsUnique = true)]
    public class PowerEntity : IDbEntity
    {
        #region IDbEntity
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion

        #region Properties
        // Annotation equivalent: [Required, MaxLength(30)]
        public string Name { get; set; } = "";
        #endregion

        #region Navigations
        // Inverse navigation: the join rows (one per character owning this power)
        public List<CharacterPowerEntity> Characters { get; set; } = new();
        #endregion
    }

    /// <summary>
    /// Repository of PowerEntity: mapping of the T_POWER table.
    /// </summary>
    public class PowerRepository : DbRepository<PowerEntity>
    {
        #region Mapping
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<PowerEntity>();

            // Annotation equivalent: [Required, MaxLength(30)]
            entity.Property(j => j.Name).IsRequired().HasMaxLength(30);

            // Annotation equivalent: [Index(nameof(Name), IsUnique = true)] on the class
            entity.HasIndex(j => j.Name).IsUnique();
        }
        #endregion
    }

    /// <summary>
    /// Entity that references a power (many-to-one relationship): CharacterPowerEntity.
    /// The static methods hold the mapping of the foreign key, written once.
    /// </summary>
    public interface IDbPower : IDbEntity
    {
        #region Contract
        /// <summary>Foreign key to T_POWER.</summary>
        int PowerId { get; set; }
        /// <summary>Reference navigation, null until it is loaded (Include, Load).</summary>
        PowerEntity? Power { get; set; }
        #endregion

        #region Mapping
        /// <summary>Maps the PowerId foreign key of the entity E.</summary>
        /// <param name="navName">Name of the inverse collection in PowerEntity (e.g. "Characters"), null if there is none.</param>
        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbPower
            => OnModelCreating(modelBuilder.Entity<E>(), navName);

        /// <summary>Maps the PowerId foreign key of the entity E: required, deletion of the power restricted.</summary>
        /// <param name="navName">Name of the inverse collection in PowerEntity (e.g. "Characters"), null if there is none.</param>
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbPower
        {
            // Annotation equivalent: [ForeignKey(nameof(Power))] on PowerId (+ [Required])
            // No annotation equivalent for OnDelete: Restrict = an owned power cannot be deleted
            entity.HasOne(e => e.Power)
                  .WithMany(navName)
                  .HasForeignKey(e => e.PowerId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
