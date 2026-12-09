using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    /// <summary>
    /// Twelve skills, shared by characters and jobs, mapped exactly like Characteristic:
    /// a complex property, one column per skill in the owner's table (Skill_Acrobatics...).
    /// - CharacterEntity: the character's own ranks (0 = untrained).
    /// - JobEntity: modifiers from -5 to +5 (0 = no effect).
    /// Total of a character = own ranks + job modifiers (+ equipment later).
    /// </summary>
    public struct Skills
    {
        public int Acrobatics    { get; set; }
        public int Athletics     { get; set; }
        public int Stealth       { get; set; }
        public int Perception    { get; set; }
        public int Persuasion    { get; set; }
        public int Intimidation  { get; set; }
        public int Arcana        { get; set; }
        public int History       { get; set; }
        public int Medicine      { get; set; }
        public int Survival      { get; set; }
        public int Insight       { get; set; }
        public int SleightOfHand { get; set; }

        public const int ModifierMin = -5;
        public const int ModifierMax = 5;

        /// <summary>Adds two sets of skills, value by value (own ranks + job modifiers).</summary>
        public static Skills operator +(Skills a, Skills b) => new Skills
        {
            Acrobatics = a.Acrobatics + b.Acrobatics,
            Athletics = a.Athletics + b.Athletics,
            Stealth = a.Stealth + b.Stealth,
            Perception = a.Perception + b.Perception,
            Persuasion = a.Persuasion + b.Persuasion,
            Intimidation = a.Intimidation + b.Intimidation,
            Arcana = a.Arcana + b.Arcana,
            History = a.History + b.History,
            Medicine = a.Medicine + b.Medicine,
            Survival = a.Survival + b.Survival,
            Insight = a.Insight + b.Insight,
            SleightOfHand = a.SleightOfHand + b.SleightOfHand
        };

        private static readonly string[] Names =
        [
            nameof(Acrobatics), nameof(Athletics), nameof(Stealth), nameof(Perception),
            nameof(Persuasion), nameof(Intimidation), nameof(Arcana), nameof(History),
            nameof(Medicine), nameof(Survival), nameof(Insight), nameof(SleightOfHand)
        ];

        /// <summary>
        /// CHECK constraint per column: job modifiers between -5 and +5.
        /// No annotation equivalent ([Range] is ignored by EF Core for the schema).
        /// </summary>
        public static void HasModifierRange<E>(ModelBuilder modelBuilder) where E : class, IDbSkills
        {
            var entity = modelBuilder.Entity<E>();
            var table = entity.Metadata.GetTableName();
            entity.ToTable(t =>
            {
                foreach (var name in Names)
                {
                    t.HasCheckConstraint($"CK_{table}_Skill_{name}",
                        $"\"Skill_{name}\" BETWEEN {ModifierMin} AND {ModifierMax}");
                }
            });
        }

        public static void OnModelCreating<E>(ModelBuilder modelBuilder) where E : class, IDbSkills
        {
            modelBuilder.Entity<E>(builder =>
            {
                // Annotation equivalent: [ComplexType] on the struct
                builder.ComplexProperty(c => c.Skills, skillBuilder =>
                {
                    // Annotation equivalent: [Column("Skill_Acrobatics")] on each property
                    skillBuilder.Property(s => s.Acrobatics).HasColumnName("Skill_" + nameof(Skills.Acrobatics));
                    skillBuilder.Property(s => s.Athletics).HasColumnName("Skill_" + nameof(Skills.Athletics));
                    skillBuilder.Property(s => s.Stealth).HasColumnName("Skill_" + nameof(Skills.Stealth));
                    skillBuilder.Property(s => s.Perception).HasColumnName("Skill_" + nameof(Skills.Perception));
                    skillBuilder.Property(s => s.Persuasion).HasColumnName("Skill_" + nameof(Skills.Persuasion));
                    skillBuilder.Property(s => s.Intimidation).HasColumnName("Skill_" + nameof(Skills.Intimidation));
                    skillBuilder.Property(s => s.Arcana).HasColumnName("Skill_" + nameof(Skills.Arcana));
                    skillBuilder.Property(s => s.History).HasColumnName("Skill_" + nameof(Skills.History));
                    skillBuilder.Property(s => s.Medicine).HasColumnName("Skill_" + nameof(Skills.Medicine));
                    skillBuilder.Property(s => s.Survival).HasColumnName("Skill_" + nameof(Skills.Survival));
                    skillBuilder.Property(s => s.Insight).HasColumnName("Skill_" + nameof(Skills.Insight));
                    skillBuilder.Property(s => s.SleightOfHand).HasColumnName("Skill_" + nameof(Skills.SleightOfHand));
                });
            });
        }
    }
}
