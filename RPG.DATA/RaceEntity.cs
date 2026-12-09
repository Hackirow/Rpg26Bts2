using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    // Annotation equivalent: [Table("T_RACE")], [Index(nameof(Name), IsUnique = true)]
    public class RaceEntity : IDbCarac
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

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
            Characteristic.OnModelCreating<RaceEntity>(modelBuilder);

            // The values of a race are modifiers: the database refuses anything outside -5..+5
            Characteristic.HasModifierRange<RaceEntity>(modelBuilder);
        }
    }
}
