using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    /// <summary>
    /// Join entity of the many-to-many relationship between characters and powers:
    /// one row = one character owns one power.
    /// An explicit entity (and not a hidden join table) so that the row has its own Id
    /// and audit columns, and can carry extra data later (level of the power...).
    /// </summary>
    // Table name T_CHARACTERPOWER comes from the DbRepository<E> convention
    // Annotation equivalent: [Table("T_CHARACTERPOWER")]
    // Annotation equivalent for the unique index: [Index(nameof(CharacterId), nameof(PowerId), IsUnique = true)]
    public class CharacterPowerEntity : IDbEntity, IDbCharacter, IDbPower
    {
        #region IDbEntity
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion

        #region Foreign keys
        // One foreign key + one reference navigation per side of the relationship
        public int CharacterId { get; set; }
        public CharacterEntity? Character { get; set; }

        public int PowerId { get; set; }
        public PowerEntity? Power { get; set; }
        #endregion
    }

    /// <summary>
    /// Repository of CharacterPowerEntity: mapping of the T_CHARACTERPOWER join table.
    /// </summary>
    public class CharacterPowerRepository : DbRepository<CharacterPowerEntity>
    {
        #region Mapping
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<CharacterPowerEntity>();

            // A character owns a given power only once.
            // Annotation equivalent: [Index(nameof(CharacterId), nameof(PowerId), IsUnique = true)] on the class
            entity.HasIndex(e => new { e.CharacterId, e.PowerId }).IsUnique();

            // Factorised mapping of the two foreign keys, with the name of the inverse collections
            IDbCharacter.OnModelCreating(entity, nameof(CharacterEntity.Powers));
            IDbPower.OnModelCreating(entity, nameof(PowerEntity.Characters));
        }
        #endregion
    }
}
