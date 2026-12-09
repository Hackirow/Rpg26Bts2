using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Runtime.InteropServices.Marshalling;

namespace RPG.DATA
{
    // Rpg.Core/Caracteristiques.cs
    public struct Characteristic
    {
        public int Force        { get; set; } = 10;
        public int Dexterite    { get; set; } = 10;
        public int Constitution { get; set; } = 10;
        public int Intelligence { get; set; } = 10;
        public int Sagesse      { get; set; } = 10;
        public int Charisme     { get; set; } = 10;
        public Characteristic()
        {
        }

        // Division entière : 7 donne -2, 15 donne +2
        public static int Modificateur(int valeur) => valeur / 2 - 5;


        public static void OnModelCreating<E>(ModelBuilder modelBuilder) where E : class, IDbCarac
        {
            modelBuilder.Entity<E>(builder =>
            {
                builder.ComplexProperty(c => c.Caracteristics, caracBuilder =>
                {
                    caracBuilder.Property(a => a.Force).HasColumnName("Carac_" + nameof(Characteristic.Force));
                    caracBuilder.Property(a => a.Dexterite).HasColumnName("Carac_" + nameof(Characteristic.Dexterite));
                    caracBuilder.Property(a => a.Constitution).HasColumnName("Carac_" + nameof(Characteristic.Constitution));
                    caracBuilder.Property(a => a.Intelligence).HasColumnName("Carac_" + nameof(Characteristic.Intelligence));
                    caracBuilder.Property(a => a.Sagesse).HasColumnName("Carac_" + nameof(Characteristic.Sagesse));
                    caracBuilder.Property(a => a.Charisme).HasColumnName("Carac_" + nameof(Characteristic.Charisme));
                });
            });
        }
    }
}
