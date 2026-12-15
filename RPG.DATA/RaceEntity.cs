using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RPG.DATA
{
    // Annotation equivalent: [Table("T_RACE")], [Index(nameof(Name), IsUnique = true)]
    public class RaceEntity : IDbCarac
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

        // Racial modifiers, from -5 to +5 (0 = no effect): same struct, same mapping as CharacterEntity
        public Characteristic Characteristics { get; set; } = new();

        public List<CharacterEntity> Characters { get; set; } = new();
    }

    public class RaceRepository : DbRepository<RaceEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<RaceEntity>();
            entity.Property(r => r.Name).IsRequired().HasMaxLength(30);
            entity.HasIndex(r => r.Name).IsUnique();

            // Factorised mapping, written once in Characteristic
            IDbCarac.OnModelCreating<RaceEntity>(modelBuilder);

            // The values of a race are modifiers: the database refuses anything outside -5..+5
            IDbCarac.HasModifierRange<RaceEntity>(modelBuilder);
        }

        public override IQueryable<RaceEntity> GetQuery(bool allInclusive = true)
        {
            var query = base.GetQuery(allInclusive);

            if (!allInclusive)
                return query;
            else
                return query.Include(e => e.Characters);
        }
    }

    public interface IDbRace : IDbEntity
    {
        int RaceId { get; set; }
        RaceEntity? Race { get; set; }


        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbRace
            => OnModelCreating(modelBuilder.Entity<E>(), navName);
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbRace
        {
            entity.HasOne(e => e.Race)
                  .WithMany(navName)
                  .HasForeignKey(e => e.RaceId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
