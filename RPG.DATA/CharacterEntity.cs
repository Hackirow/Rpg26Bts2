using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    // Annotation equivalent: [Table("T_CHARACTER")]
    public class CharacterEntity : IDbCarac, IDbSkills
    {
        // Annotation equivalent: [Key] (useless here: "Id" is the convention)
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Annotation equivalent: [Required, MaxLength(30)]
        public string Name { get; set; } = "";
        public int Level { get; set; } = 1;
        public int HpMax { get; set; }
        public int HpActual { get; set; }
        public int Energy { get; set; }

        // Own values of the character: 10 everywhere by default
        public Characteristic Characteristics { get; set; } = Characteristic.All(10);
        // Own ranks of the character: 0 everywhere by default (untrained)
        public Skills Skills { get; set; } = new();

        // Foreign key + reference navigation.
        // Convention: a property named <Navigation>Id (JobId for Job) is detected as the FK.
        // int (not int?) => the relationship is required: a character always has a job.
        // Annotation equivalent: [ForeignKey(nameof(Job))] on JobId, or [ForeignKey(nameof(JobId))] on Job
        public int JobId { get; set; }
        public JobEntity? Job { get; set; }

        public int RaceId { get; set; }
        public RaceEntity? Race { get; set; }

        // Totals: computed, not stored (a method creates no column).
        // Race and Job must be loaded (Include), otherwise the modifiers are ignored.
        // Later: + equipment modifiers.
        public Characteristic TotalCharacteristics()
            => Characteristics + (Race?.Characteristics ?? new Characteristic());

        public Skills TotalSkills()
            => Skills + (Job?.Skills ?? new Skills());
    }

    public class CharacterRepository : DbRepository<CharacterEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<CharacterEntity>();

            // Annotation equivalent: [Required, MaxLength(30)]
            entity.Property(c => c.Name).IsRequired().HasMaxLength(30);

            Characteristic.OnModelCreating<CharacterEntity>(modelBuilder);
            Skills.OnModelCreating<CharacterEntity>(modelBuilder);

            // One job, many characters. Everything below would be found by convention
            // except OnDelete: written out to make the relationship readable.
            // Annotation equivalents: [ForeignKey(nameof(JobId))] on Job,
            // [InverseProperty(nameof(JobEntity.Characters))] on Job,
            // [DeleteBehavior(DeleteBehavior.Restrict)] on Job (EF Core 7+)
            entity.HasOne(c => c.Job)
                  .WithMany(j => j.Characters)
                  .HasForeignKey(c => c.JobId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Race)
                  .WithMany(r => r.Characters)
                  .HasForeignKey(c => c.RaceId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);
        }

        // Characters are read with their job and race (eager loading)
        public override List<CharacterEntity> GetAll()
        {
            using var context = new RpgDbContext();
            return context.Set<CharacterEntity>()
                          .Include(c => c.Job)
                          .Include(c => c.Race)
                          .ToList();
        }

        public override CharacterEntity? GetById(int id)
        {
            using var context = new RpgDbContext();
            return context.Set<CharacterEntity>()
                          .Include(c => c.Job)
                          .Include(c => c.Race)
                          .FirstOrDefault(c => c.Id == id);
        }
    }
}
