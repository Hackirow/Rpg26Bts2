using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace RPG.DATA
{
    // Table name T_JOB comes from the DbRepository<E> convention
    // Annotation equivalent: [Table("T_JOB")]
    // Annotation equivalent for the unique index: [Index(nameof(Name), IsUnique = true)]
    public class JobEntity : IDbSkill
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

        // Job modifiers on skills, from -5 to +5 (0 = no effect): same struct, same mapping as CharacterEntity
        public Skill Skills { get; set; } = new();

        // Inverse navigation: the characters having this job (one job, many characters)
        public List<CharacterEntity> Characters { get; set; } = new();
    }

    public class JobRepository : DbRepository<JobEntity>
    {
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

        public override IQueryable<JobEntity> GetQuery(bool allInclusive = true)
        {
            var query = base.GetQuery(allInclusive);
            if (!allInclusive)
                return query;
            else
                return query.Include(e => e.Characters);
        }
    }


    public interface IDbJob : IDbEntity
    {
        int JobId { get; set; }
        JobEntity? Job { get; set; }

        public static void OnModelCreating<E>(ModelBuilder modelBuilder, string? navName = null) where E : class, IDbJob
            => OnModelCreating(modelBuilder.Entity<E>(), navName);
        public static void OnModelCreating<E>(EntityTypeBuilder<E> entity, string? navName = null) where E : class, IDbJob
        {
            entity.HasOne(e => e.Job)
                  .WithMany(navName)
                  .HasForeignKey(e => e.JobId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
