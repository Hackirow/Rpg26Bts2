using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPG.DATA
{
    public class CharacterPowerEntity : IDbEntity, IDbCharacter, IDbPower
    {
        #region DbEntity
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion

        public int CharacterId { get; set; }
        public CharacterEntity? Character { get; set; }

        public int PowerId { get; set; }
        public PowerEntity? Power { get; set; }
    }

    public class CharacterPowerRepository : DbRepository<CharacterPowerEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<CharacterPowerEntity>();

            entity.HasIndex(e => new{e.CharacterId, e.PowerId}).IsUnique();

            IDbCharacter.OnModelCreating(entity, nameof(CharacterEntity.Powers));
            IDbPower.OnModelCreating(entity, nameof(PowerEntity.Characters));
        }
    }
}
