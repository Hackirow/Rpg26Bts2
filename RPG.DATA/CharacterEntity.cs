using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RPG.DATA
{
    /// <summary>
    /// Character played or met in the game.
    /// Own values (characteristics, skills) + a job and a race (foreign keys) + powers (many-to-many).
    /// </summary>
    // Table name T_CHARACTER comes from the DbRepository<E> convention
    // Annotation equivalent: [Table("T_CHARACTER")]
    public class CharacterEntity : IDbCarac, IDbSkill, IDbJob, IDbRace
    {
        #region IDbEntity
        // Annotation equivalent: [Key] (useless here: "Id" is the convention)
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion

        #region Properties
        // Annotation equivalent: [Required, MaxLength(30)]
        public string Name { get; set; } = "";
        public int Level { get; set; } = 1;
        public int HpMax { get; set; }
        public int HpActual { get; set; }
        public int Energy { get; set; }

        // Own values of the character: 10 everywhere by default
        public Characteristic Characteristics { get; set; } = Characteristic.All(10);
        // Own ranks of the character: 0 everywhere by default (untrained)
        public Skill Skills { get; set; } = new();
        #endregion

        #region Foreign keys
        // Foreign key + reference navigation.
        // Convention: a property named <Navigation>Id (JobId for Job) is detected as the FK.
        // int (not int?) => the relationship is required: a character always has a job.
        // Annotation equivalent: [ForeignKey(nameof(Job))] on JobId, or [ForeignKey(nameof(JobId))] on Job
        public int JobId { get; set; }
        public JobEntity? Job { get; set; }

        // Same pattern for the race: required, mapped by IDbRace.OnModelCreating
        public int RaceId { get; set; }
        public RaceEntity? Race { get; set; }
        #endregion

        #region Navigations
        // Many-to-many with PowerEntity, through the join entity CharacterPowerEntity.
        // Empty until it is loaded (Include, or explicit loading with Entry(...).Collection(...).Load()).
        public List<CharacterPowerEntity> Powers { get; set; } = new();
        #endregion

        #region Computed values
        // Totals: computed, not stored (a method creates no column).
        // Race and Job must be loaded (Include), otherwise the modifiers are ignored.
        // Later: + equipment modifiers.

        /// <summary>Own characteristics + race modifiers (race ignored if not loaded).</summary>
        public Characteristic TotalCharacteristics()
            => Characteristics + (Race?.Characteristics ?? new Characteristic());

        /// <summary>Own skills + job modifiers (job ignored if not loaded).</summary>
        public Skill TotalSkills()
            => Skills + (Job?.Skills ?? new Skill());
        #endregion
    }

    /// <summary>
    /// Repository of CharacterEntity: mapping of the T_CHARACTER table and queries including the job and the race.
    /// </summary>
    public class CharacterRepository : DbRepository<CharacterEntity>
    {
        #region Mapping
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<CharacterEntity>();

            // Annotation equivalent: [Required, MaxLength(30)]
            entity.Property(c => c.Name).IsRequired().HasMaxLength(30);

            // Factorised mapping of the complex properties (no CHECK constraint: own values, not modifiers)
            IDbCarac.OnModelCreating<CharacterEntity>(modelBuilder);
            IDbSkill.OnModelCreating<CharacterEntity>(modelBuilder);

            // Factorised mapping of the foreign keys, with the name of the inverse collections
            IDbRace.OnModelCreating(entity, nameof(RaceEntity.Characters));
            IDbJob.OnModelCreating(entity, nameof(JobEntity.Characters));
        }
        #endregion

        #region Read
        /// <summary>
        /// Query on T_CHARACTER. With allInclusive, the job and the race are loaded too
        /// (eager loading), so that TotalCharacteristics and TotalSkills take the modifiers into account.
        /// </summary>
        public override IQueryable<CharacterEntity> GetQuery(RpgDbContext context, bool allInclusive = true)
        {
            var query = base.GetQuery(context, allInclusive);

            if (!allInclusive)
                return query;
            else
            {
                return query.Include(e => e.Job)
                            .Include(e => e.Race);
            }
        }
        #endregion
    }

    /// <summary>
    /// Entity that references a character (many-to-one relationship): CharacterPowerEntity.
    /// The static methods hold the mapping of the foreign key, written once.
    /// </summary>
    public interface IDbCharacter : IDbEntity
    {
        #region Contract
        /// <summary>Foreign key to T_CHARACTER.</summary>
        int CharacterId { get; set; }
        /// <summary>Reference navigation, null until it is loaded (Include, Load).</summary>
        CharacterEntity? Character { get; set; }
        #endregion

        #region Mapping
        /// <summary>Maps the CharacterId foreign key of the entity E.</summary>
        /// <param name="navName">Name of the inverse collection in CharacterEntity (e.g. "Powers"), null if there is none.</param>
        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbCharacter
            => OnModelCreating(modelBuilder.Entity<E>(), navName);

        /// <summary>Maps the CharacterId foreign key of the entity E: required, deletion of the character restricted.</summary>
        /// <param name="navName">Name of the inverse collection in CharacterEntity (e.g. "Powers"), null if there is none.</param>
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbCharacter
        {
            // Annotation equivalent: [ForeignKey(nameof(Character))] on CharacterId (+ [Required])
            // No annotation equivalent for OnDelete: Restrict = a character owning powers cannot be deleted
            entity.HasOne(e => e.Character)
                  .WithMany(navName)
                  .HasForeignKey(e => e.CharacterId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
