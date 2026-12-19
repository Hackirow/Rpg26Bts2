using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RPG.DATA
{
    /// <summary>
    /// Race of a character (Human, Elf...): reference data.
    /// A race gives characteristic modifiers to every character of this race.
    /// </summary>
    // Table name T_RACE comes from the DbRepository<E> convention
    // Annotation equivalent: [Table("T_RACE")], [Index(nameof(Name), IsUnique = true)]
    public class RaceEntity : IDbCarac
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

        // Racial modifiers, from -5 to +5 (0 = no effect): same struct, same mapping as CharacterEntity
        public Characteristic Characteristics { get; set; } = new();
        #endregion

        #region Navigations
        // Inverse navigation: the characters of this race (one race, many characters)
        public List<CharacterEntity> Characters { get; set; } = new();
        #endregion
    }

    /// <summary>
    /// Repository of RaceEntity: mapping of the T_RACE table and queries including the characters.
    /// </summary>
    public class RaceRepository : DbRepository<RaceEntity>
    {
        #region Mapping
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<RaceEntity>();

            // Annotation equivalent: [Required, MaxLength(30)]
            entity.Property(r => r.Name).IsRequired().HasMaxLength(30);

            // Annotation equivalent: [Index(nameof(Name), IsUnique = true)] on the class
            entity.HasIndex(r => r.Name).IsUnique();

            // Factorised mapping, written once in Characteristic
            IDbCarac.OnModelCreating<RaceEntity>(modelBuilder);

            // The values of a race are modifiers: the database refuses anything outside -5..+5
            IDbCarac.HasModifierRange<RaceEntity>(modelBuilder);
        }
        #endregion

        #region Read
        /// <summary>
        /// Query on T_RACE. With allInclusive, the characters of each race are loaded too
        /// (eager loading: one query with a JOIN).
        /// </summary>
        public override IQueryable<RaceEntity> GetQuery(RpgDbContext context, bool allInclusive = true)
        {
            var query = base.GetQuery(context, allInclusive);

            if (!allInclusive)
                return query;
            else
                return query.Include(e => e.Characters);
        }
        #endregion
    }

    /// <summary>
    /// Entity that references a race (many-to-one relationship): CharacterEntity.
    /// The static methods hold the mapping of the foreign key, written once.
    /// </summary>
    public interface IDbRace : IDbEntity
    {
        #region Contract
        /// <summary>Foreign key to T_RACE.</summary>
        int RaceId { get; set; }
        /// <summary>Reference navigation, null until it is loaded (Include, Load).</summary>
        RaceEntity? Race { get; set; }
        #endregion

        #region Mapping
        /// <summary>Maps the RaceId foreign key of the entity E.</summary>
        /// <param name="navName">Name of the inverse collection in RaceEntity (e.g. "Characters"), null if there is none.</param>
        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbRace
            => OnModelCreating(modelBuilder.Entity<E>(), navName);

        /// <summary>Maps the RaceId foreign key of the entity E: required, deletion of the race restricted.</summary>
        /// <param name="navName">Name of the inverse collection in RaceEntity (e.g. "Characters"), null if there is none.</param>
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbRace
        {
            // Annotation equivalent: [ForeignKey(nameof(Race))] on RaceId (+ [Required])
            // No annotation equivalent for OnDelete: Restrict = a used race cannot be deleted
            entity.HasOne(e => e.Race)
                  .WithMany(navName)
                  .HasForeignKey(e => e.RaceId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
