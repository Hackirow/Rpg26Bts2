using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    /// <summary>
    /// The six characteristics, shared by characters and races.
    /// - CharacterEntity: the character's own values (10 = average).
    /// - RaceEntity: modifiers from -5 to +5 (0 = no effect).
    /// Total of a character = own values + race modifiers (+ equipment later).
    /// Mapped as a complex property: no table of its own, one column per value
    /// in the table of the owning entity (Carac_Strength, Carac_Dexterity...).
    /// </summary>
    public struct Characteristic
    {
        #region Bounds
        /// <summary>Lowest modifier accepted for a race (CHECK constraint).</summary>
        public const int ModifierMin = -5;
        /// <summary>Highest modifier accepted for a race (CHECK constraint).</summary>
        public const int ModifierMax = 5;
        #endregion

        #region Values
        // No initializer: new Characteristic() gives 0 everywhere = neutral modifiers
        public int Strength     { get; set; }
        public int Dexterity    { get; set; }
        public int Constitution { get; set; }
        public int Intelligence { get; set; }
        public int Wisdom       { get; set; }
        public int Charisma     { get; set; }

        /// <summary>
        /// Names of the six characteristics, in the declaration order.
        /// Used to build one CHECK constraint per column (IDbCarac.HasModifierRange).
        /// nameof: a renamed property cannot be forgotten here, the compiler checks it.
        /// </summary>
        public static readonly string[] Names =
        [
            nameof(Strength), nameof(Dexterity), nameof(Constitution),
            nameof(Intelligence), nameof(Wisdom), nameof(Charisma)
        ];
        #endregion

        #region Factory and calculation
        /// <summary>
        /// Same value for the six characteristics: Characteristic.All(10) for a character.
        /// A factory method and not a constructor: EF Core must be able to build the struct
        /// with its parameterless constructor when it reads a row.
        /// </summary>
        public static Characteristic All(int value) => new Characteristic
        {
            Strength = value, Dexterity = value, Constitution = value,
            Intelligence = value, Wisdom = value, Charisma = value
        };

        /// <summary>
        /// Modifier given by a characteristic value: value / 2 - 5.
        /// Integer division: 7 gives -2, 10 gives 0, 15 gives +2.
        /// </summary>
        public static int Modifier(int value) => value / 2 - 5;

        /// <summary>Adds two sets of characteristics, value by value (own values + race modifiers).</summary>
        public static Characteristic operator +(Characteristic a, Characteristic b) => new Characteristic
        {
            Strength = a.Strength + b.Strength,
            Dexterity = a.Dexterity + b.Dexterity,
            Constitution = a.Constitution + b.Constitution,
            Intelligence = a.Intelligence + b.Intelligence,
            Wisdom = a.Wisdom + b.Wisdom,
            Charisma = a.Charisma + b.Charisma
        };
        #endregion
    }

    /// <summary>
    /// Entity that owns a set of characteristics (CharacterEntity, RaceEntity).
    /// The static methods hold the mapping, written once and reused by every implementing entity.
    /// </summary>
    public interface IDbCarac : IDbEntity
    {
        #region Contract
        Characteristic Characteristics { get; set; }
        #endregion

        #region Mapping
        /// <summary>
        /// Maps the Characteristics complex property of any entity implementing IDbCarac.
        /// Written once, reused by CharacterRepository and RaceRepository.
        /// </summary>
        public static void OnModelCreating<E>(ModelBuilder modelBuilder) where E : class, IDbCarac
        {
            modelBuilder.Entity<E>(builder =>
            {
                // Annotation equivalent: [ComplexType] on the struct (EF Core 8+)
                builder.ComplexProperty(c => c.Characteristics, caracBuilder =>
                {
                    // Annotation equivalent: [Column("Carac_Strength")] on each property
                    caracBuilder.Property(a => a.Strength).HasColumnName("Carac_" + nameof(Characteristic.Strength));
                    caracBuilder.Property(a => a.Dexterity).HasColumnName("Carac_" + nameof(Characteristic.Dexterity));
                    caracBuilder.Property(a => a.Constitution).HasColumnName("Carac_" + nameof(Characteristic.Constitution));
                    caracBuilder.Property(a => a.Intelligence).HasColumnName("Carac_" + nameof(Characteristic.Intelligence));
                    caracBuilder.Property(a => a.Wisdom).HasColumnName("Carac_" + nameof(Characteristic.Wisdom));
                    caracBuilder.Property(a => a.Charisma).HasColumnName("Carac_" + nameof(Characteristic.Charisma));
                });
            });
        }

        /// <summary>
        /// Adds a CHECK constraint per column: the values are modifiers between -5 and +5.
        /// No annotation equivalent: [Range(-5, 5)] is a validation attribute, EF Core ignores it for the schema.
        /// </summary>
        public static void HasModifierRange<E>(ModelBuilder modelBuilder) where E : class, IDbCarac
        {
            var entity = modelBuilder.Entity<E>();
            var table = entity.Metadata.GetTableName();
            entity.ToTable(t =>
            {
                foreach (var name in Characteristic.Names)
                {
                    // Generated SQL: CONSTRAINT CK_T_RACE_Carac_Strength CHECK ("Carac_Strength" BETWEEN -5 AND 5)
                    t.HasCheckConstraint($"CK_{table}_Carac_{name}",
                        $"\"Carac_{name}\" BETWEEN {Characteristic.ModifierMin} AND {Characteristic.ModifierMax}");
                }
            });
        }
        #endregion
    }
}
