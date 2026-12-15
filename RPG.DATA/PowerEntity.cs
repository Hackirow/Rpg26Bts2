using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RPG.DATA
{
    // Table name T_POWER comes from the DbRepository<E> convention
    // Annotation equivalent: [Table("T_POWER")]
    // Annotation equivalent for the unique index: [Index(nameof(Name), IsUnique = true)]
    public class PowerEntity : IDbEntity
    {
        #region DbEntity
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion

        // Annotation equivalent: [Required, MaxLength(30)]
        public string Name { get; set; } = "";


        public List<CharacterPowerEntity> Characters { get; set; } = new();
    }

    public class PowerRepository : DbRepository<PowerEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<PowerEntity>();

            // Annotation equivalent: [Required, MaxLength(30)]
            entity.Property(j => j.Name).IsRequired().HasMaxLength(30);

            // Annotation equivalent: [Index(nameof(Name), IsUnique = true)] on the class
            entity.HasIndex(j => j.Name).IsUnique();
        }

    }


    public interface IDbPower : IDbEntity
    {
        int PowerId { get; set; }
        PowerEntity? Power { get; set; }

        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbPower
            => OnModelCreating(modelBuilder.Entity<E>(), navName);
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbPower
        {
            entity.HasOne(e => e.Power)
                  .WithMany(navName)
                  .HasForeignKey(e => e.PowerId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
