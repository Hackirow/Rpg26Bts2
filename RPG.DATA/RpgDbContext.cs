using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPG.DATA
{
    public class RpgDbContext : DbContext
    {
        //public DbSet<CharacterEntity> Personnages {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Chemin absolu : la base ne dépend pas du dossier de lancement
            var dossier = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var fichier = Path.Combine(dossier, "RpgManager", "rpg.db");
            Directory.CreateDirectory(Path.GetDirectoryName(fichier)!);
            options.UseSqlite($"Data Source={fichier}")
                   .LogTo(Console.WriteLine, LogLevel.Error); // le SQL réellement exécuté
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Each repository describes the mapping of its own entity
            new JobRepository().OnModelCreating(modelBuilder);
            new RaceRepository().OnModelCreating(modelBuilder);
            new CharacterRepository().OnModelCreating(modelBuilder);
            new PowerRepository().OnModelCreating(modelBuilder);
            new CharacterPowerRepository().OnModelCreating(modelBuilder);
        }

    }
}
