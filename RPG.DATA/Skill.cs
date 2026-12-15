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
    public struct Skill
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

        public const int ModifierMin = 0;
        public const int ModifierMax = 10;

        /// <summary>Adds two sets of skills, value by value (own ranks + job modifiers).</summary>
        public static Skill operator +(Skill a, Skill b) => new Skill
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

        public static readonly string[] Names =
        [
            nameof(Acrobatics), nameof(Athletics), nameof(Stealth), nameof(Perception),
            nameof(Persuasion), nameof(Intimidation), nameof(Arcana), nameof(History),
            nameof(Medicine), nameof(Survival), nameof(Insight), nameof(SleightOfHand)
        ];


    }


    public interface IDbSkill : IDbEntity
    {
        Skill Skills { get; set; }

        /// <summary>
        /// CHECK constraint per column: job modifiers between -5 and +5.
        /// No annotation equivalent ([Range] is ignored by EF Core for the schema).
        /// </summary>
        public static void HasModifierRange<E>(ModelBuilder modelBuilder) where E : class, IDbSkill
        {
            var entity = modelBuilder.Entity<E>();
            var table = entity.Metadata.GetTableName();
            entity.ToTable(t =>
            {
                foreach (var name in Skill.Names)
                {
                    t.HasCheckConstraint($"CK_{table}_Skill_{name}",
                        $"\"Skill_{name}\" BETWEEN {Skill.ModifierMin} AND {Skill.ModifierMax}");
                }
            });
        }

        public static void OnModelCreating<E>(ModelBuilder modelBuilder) where E : class, IDbSkill
        {
            modelBuilder.Entity<E>(builder =>
            {
                // Annotation equivalent: [ComplexType] on the struct
                builder.ComplexProperty(c => c.Skills, skillBuilder =>
                {
                    // Annotation equivalent: [Column("Skill_Acrobatics")] on each property
                    skillBuilder.Property(s => s.Acrobatics).HasColumnName("Skill_" + nameof(Skill.Acrobatics));
                    skillBuilder.Property(s => s.Athletics).HasColumnName("Skill_" + nameof(Skill.Athletics));
                    skillBuilder.Property(s => s.Stealth).HasColumnName("Skill_" + nameof(Skill.Stealth));
                    skillBuilder.Property(s => s.Perception).HasColumnName("Skill_" + nameof(Skill.Perception));
                    skillBuilder.Property(s => s.Persuasion).HasColumnName("Skill_" + nameof(Skill.Persuasion));
                    skillBuilder.Property(s => s.Intimidation).HasColumnName("Skill_" + nameof(Skill.Intimidation));
                    skillBuilder.Property(s => s.Arcana).HasColumnName("Skill_" + nameof(Skill.Arcana));
                    skillBuilder.Property(s => s.History).HasColumnName("Skill_" + nameof(Skill.History));
                    skillBuilder.Property(s => s.Medicine).HasColumnName("Skill_" + nameof(Skill.Medicine));
                    skillBuilder.Property(s => s.Survival).HasColumnName("Skill_" + nameof(Skill.Survival));
                    skillBuilder.Property(s => s.Insight).HasColumnName("Skill_" + nameof(Skill.Insight));
                    skillBuilder.Property(s => s.SleightOfHand).HasColumnName("Skill_" + nameof(Skill.SleightOfHand));
                });
            });
        }
    }
}
