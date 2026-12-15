using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RPG.DATA
{
    // Annotation equivalent: [Table("T_CHARACTER")]
    public class CharacterEntity : IDbCarac, IDbSkill, IDbJob, IDbRace
    {
        #region DbEntity
        // Annotation equivalent: [Key] (useless here: "Id" is the convention)
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion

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

        #region ForeignKey
        // Foreign key + reference navigation.
        // Convention: a property named <Navigation>Id (JobId for Job) is detected as the FK.
        // int (not int?) => the relationship is required: a character always has a job.
        // Annotation equivalent: [ForeignKey(nameof(Job))] on JobId, or [ForeignKey(nameof(JobId))] on Job
        public int JobId { get; set; }
        public JobEntity? Job { get; set; }

        public int RaceId { get; set; }
        public RaceEntity? Race { get; set; }
        #endregion

        #region List
        public List<CharacterPowerEntity> Powers { get; set; } = new();
        #endregion

        #region Calculate
        // Totals: computed, not stored (a method creates no column).
        // Race and Job must be loaded (Include), otherwise the modifiers are ignored.
        // Later: + equipment modifiers.
        public Characteristic TotalCharacteristics()
            => Characteristics + (Race?.Characteristics ?? new Characteristic());

        public Skill TotalSkills()
            => Skills + (Job?.Skills ?? new Skill());
        #endregion
    }

    public class CharacterRepository : DbRepository<CharacterEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<CharacterEntity>();

            // Annotation equivalent: [Required, MaxLength(30)]
            entity.Property(c => c.Name).IsRequired().HasMaxLength(30);

            IDbCarac.OnModelCreating<CharacterEntity>(modelBuilder);
            IDbSkill.OnModelCreating<CharacterEntity>(modelBuilder);

            IDbRace.OnModelCreating(entity, nameof(RaceEntity.Characters));
            IDbJob.OnModelCreating(entity, nameof(JobEntity.Characters));
        }


        public override IQueryable<CharacterEntity> GetQuery(bool allInclusive = true)
        {
            var query =  base.GetQuery(allInclusive);

            if(!allInclusive)
                return query;
            else
            {
                return query.Include(e => e.Job)
                            .Include(e => e.Race);
            }
        }
    }

    public interface IDbCharacter : IDbEntity
    {
        int CharacterId { get; set; }
        CharacterEntity? Character { get; set; }

        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbCharacter
            => OnModelCreating(modelBuilder.Entity<E>(), navName);
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbCharacter
        {
            entity.HasOne(e => e.Character)
                  .WithMany(navName)
                  .HasForeignKey(e => e.CharacterId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
