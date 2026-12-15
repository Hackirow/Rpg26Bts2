using Microsoft.EntityFrameworkCore;
using RPG.DATA;

public class Program
{
    private static void Main(string[] args)
    {
        // No migration yet: the schema changed, so the database is rebuilt from the model
        using (var context = new RpgDbContext())
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }

        var jobRepository = new JobRepository();
        var raceRepository = new RaceRepository();
        var characterRepository = new CharacterRepository();

        // 1. Reference data: jobs and their skill modifiers (-5..+5)
        jobRepository.Insert(new JobEntity
        {
            Name = "Warrior",
            Skills = new Skill { Athletics = 2, Intimidation = 1, Survival = 1, Arcana = 0 }
        }, "SANDBOX");
        jobRepository.Insert(new JobEntity
        {
            Name = "Mage",
            Skills = new Skill { Arcana = 2, History = 1, Insight = 1, Athletics = 0}
        }, "SANDBOX");
        jobRepository.Insert(new JobEntity
        {
            Name = "Rogue",
            Skills = new Skill { Stealth = 2, Acrobatics = 1, SleightOfHand = 1, Persuasion = 0 }
        }, "SANDBOX");
        jobRepository.Insert(new JobEntity
        {
            Name = "Cleric",
            Skills = new Skill { Medicine = 2, Insight = 1, Persuasion = 1, Stealth = 0 }
        }, "SANDBOX");

        // 2. Reference data: races and their characteristic modifiers (-5..+5)
        raceRepository.Insert(new RaceEntity
        {
            Name = "Human",
            Characteristics = new Characteristic { Charisma = 1 }
        }, "SANDBOX");
        raceRepository.Insert(new RaceEntity
        {
            Name = "Elf",
            Characteristics = new Characteristic { Dexterity = 2, Constitution = -1 }
        }, "SANDBOX");
        raceRepository.Insert(new RaceEntity
        {
            Name = "Dwarf",
            Characteristics = new Characteristic { Constitution = 2, Charisma = -1 }
        }, "SANDBOX");
        raceRepository.Insert(new RaceEntity
        {
            Name = "Halfling",
            Characteristics = new Characteristic { Dexterity = 2, Strength = -1 }
        }, "SANDBOX");

        Console.WriteLine("Jobs : " + string.Join(", ", jobRepository.GetAll().Select(j => $"{j.Id}-{j.Name}")));
        Console.WriteLine("Races: " + string.Join(", ", raceRepository.GetAll().Select(r => $"{r.Id}-{r.Name}")));
        Console.ReadLine();
        Console.Clear();

        // A modifier outside -5..+5 is refused by the CHECK constraint
        try
        {
            raceRepository.Insert(new RaceEntity { Name = "Giant", Characteristics = new Characteristic { Strength = 8 } }, "SANDBOX");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("Giant refused: " + ex.InnerException?.Message);
            Console.ReadLine();
            Console.Clear();
        }

        // 3. Characters: own values, the job and the race are given by their foreign key
        var warrior = jobRepository.GetAll().First(j => j.Name == "Warrior");
        var rogue = jobRepository.GetAll().First(j => j.Name == "Rogue");
        var human = raceRepository.GetAll().First(r => r.Name == "Human");
        var elf = raceRepository.GetAll().First(r => r.Name == "Elf");

        var aragorn = new CharacterEntity
        {
            Name = "Aragorn",
            HpMax = 100,
            HpActual = 100,
            Energy = 100,
            JobId = warrior.Id,
            RaceId = human.Id,
            Characteristics = Characteristic.All(10) with { Strength = 14, Wisdom = 12 },
            Skills = new Skill { Survival = 2, Perception = 1 }
        };
        characterRepository.Insert(aragorn, "SANDBOX");

        var legolas = new CharacterEntity
        {
            Name = "Legolas",
            HpMax = 80,
            HpActual = 80,
            Energy = 100,
            JobId = rogue.Id,
            RaceId = elf.Id,
            Characteristics = Characteristic.All(10) with { Dexterity = 15 },
            Skills = new Skill { Perception = 3, Stealth = 1 }
        };
        characterRepository.Insert(legolas, "SANDBOX");

        // 4. Reading with the related data (Include in CharacterRepository)
        Console.WriteLine();
        Console.WriteLine("Characters:");
        foreach (var c in characterRepository.GetAll())
        {
            // Total = own value + modifier of the race (characteristics) or of the job (skills)
            var total = c.TotalCharacteristics();
            var skills = c.TotalSkills();
            Console.WriteLine($"{c.Id} - {c.Name}, {c.Race?.Name} {c.Job?.Name}");
            Console.WriteLine($"    DEX {c.Characteristics.Dexterity} {c.Race?.Characteristics.Dexterity:+0;-0;+0} = {total.Dexterity} " +
                              $"(modifier {Characteristic.Modifier(total.Dexterity):+0;-0;+0})");
            Console.WriteLine($"    Stealth {c.Skills.Stealth} {c.Job?.Skills.Stealth:+0;-0;+0} = {skills.Stealth}, " +
                              $"Survival {c.Skills.Survival} {c.Job?.Skills.Survival:+0;-0;+0} = {skills.Survival}");
        }
        Console.ReadLine();
        Console.Clear();

        // 5. Update: Legolas changes job. Only the foreign key is modified.
        var toUpdate = characterRepository.GetById(legolas.Id)!;
        toUpdate.JobId = warrior.Id;
        toUpdate.Job = null; // the loaded navigation would otherwise contradict JobId
        toUpdate.Race = null;
        characterRepository.Update(toUpdate, "SANDBOX");
        Console.WriteLine($"After update: {characterRepository.GetById(legolas.Id)!.Job?.Name}");

        // 6. Restrict: a job still used by a character cannot be deleted
        try
        {
            jobRepository.Delete(warrior, "SANDBOX");
            Console.WriteLine("Warrior deleted (unexpected)");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("Delete refused: " + ex.InnerException?.Message);
            Console.ReadLine();
            Console.Clear();
        }


        // 7. An unused job can be deleted
        var cleric = jobRepository.GetAll().First(j => j.Name == "Cleric");
        Console.WriteLine("Cleric deleted: " + jobRepository.Delete(cleric, "SANDBOX"));

        Console.ReadLine();
        Console.Clear();

        // 8. A character pointing to a job that does not exist is refused by the database
        try
        {
            characterRepository.Insert(new CharacterEntity { Name = "Nobody", JobId = 999, RaceId = human.Id }, "SANDBOX");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("Insert refused: " + ex.InnerException?.Message);
            Console.ReadLine();
            Console.Clear();
        }
    }
}
