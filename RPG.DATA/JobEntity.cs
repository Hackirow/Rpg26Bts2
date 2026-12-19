using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RPG.DATA
{
    /// <summary>
    /// Job of a character (Warrior, Mage...): reference data.
    /// A job gives skill modifiers to every character having it.
    /// </summary>
    // Table name T_JOB comes from the DbRepository<E> convention
    // Annotation equivalent: [Table("T_JOB")]
    // Annotation equivalent for the unique index: [Index(nameof(Name), IsUnique = true)]
    public class JobEntity : IDbSkill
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

        // Job modifiers on skills, from -5 to +5 (0 = no effect): same struct, same mapping as CharacterEntity
        public Skill Skills { get; set; } = new();
        #endregion

        #region Navigations
        // Inverse navigation: the characters having this job (one job, many characters)
        public List<CharacterEntity> Characters { get; set; } = new();
        #endregion
    }

    /// <summary>
    /// Repository of JobEntity: mapping of the T_JOB table and queries including the characters.
    /// </summary>
    public class JobRepository : DbRepository<JobEntity>
    {
        #region Mapping
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<JobEntity>();

            // Annotation equivalent: [Required, MaxLength(30)]
            entity.Property(j => j.Name).IsRequired().HasMaxLength(30);

            // Annotation equivalent: [Index(nameof(Name), IsUnique = true)] on the class
            entity.HasIndex(j => j.Name).IsUnique();

            // Factorised mapping, written once in Skills
            IDbSkill.OnModelCreating<JobEntity>(modelBuilder);

            // The values of a job are modifiers: the database refuses anything outside -5..+5
            IDbSkill.HasModifierRange<JobEntity>(modelBuilder);
        }
        #endregion

        #region Read
        /// <summary>
        /// Query on T_JOB. With allInclusive, the characters of each job are loaded too
        /// (eager loading: one query with a JOIN).
        /// </summary>
        public override IQueryable<JobEntity> GetQuery(RpgDbContext context, bool allInclusive = true)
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
    /// Entity that references a job (many-to-one relationship): CharacterEntity.
    /// The static methods hold the mapping of the foreign key, written once.
    /// </summary>
    public interface IDbJob : IDbEntity
    {
        #region Contract
        /// <summary>Foreign key to T_JOB.</summary>
        int JobId { get; set; }
        /// <summary>Reference navigation, null until it is loaded (Include, Load).</summary>
        JobEntity? Job { get; set; }
        #endregion

        #region Mapping
        /// <summary>Maps the JobId foreign key of the entity E.</summary>
        /// <param name="navName">Name of the inverse collection in JobEntity (e.g. "Characters"), null if there is none.</param>
        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbJob
            => OnModelCreating(modelBuilder.Entity<E>(), navName);

        /// <summary>Maps the JobId foreign key of the entity E: required, deletion of the job restricted.</summary>
        /// <param name="navName">Name of the inverse collection in JobEntity (e.g. "Characters"), null if there is none.</param>
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbJob
        {
            // Annotation equivalent: [ForeignKey(nameof(Job))] on JobId (+ [Required])
            // No annotation equivalent for OnDelete: Restrict = a used job cannot be deleted
            entity.HasOne(e => e.Job)
                  .WithMany(navName)
                  .HasForeignKey(e => e.JobId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
