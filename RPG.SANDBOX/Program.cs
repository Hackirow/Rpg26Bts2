using Microsoft.EntityFrameworkCore;
using RPG.DATA;

/// <summary>
/// Sandbox of the course: one method per point of the course, grouped by session (#region).
/// Main is only a hub: comment / uncomment a call to test (or skip) a point of the course.
/// The methods find their data by name (Warrior, Legolas...): a method needs the data
/// created by the methods called before it, so the order of the calls in Main matters.
/// </summary>
public class Program
{
    #region Shared objects
    /// <summary>User written in the audit columns (CreatedBy, UpdatedBy).</summary>
    private const string User = "SANDBOX";

    // A repository holds no data (each method opens its own context): one instance of each is enough
    private static readonly JobRepository jobRepository = new();
    private static readonly RaceRepository raceRepository = new();
    private static readonly CharacterRepository characterRepository = new();
    private static readonly PowerRepository powerRepository = new();
    private static readonly CharacterPowerRepository characterPowerRepository = new();
    #endregion

    #region Hub
    private static void Main(string[] args)
    {
        // S01-S02 - EF Core basics: database, insertion, reading
        ResetDatabase();
        SeedJobs();
        SeedRaces();
        ShowJobsAndRaces();

        // S02-S03 - Constraints and one-to-many relationships (foreign keys)
        CheckConstraintRefusesOutOfRangeModifier();
        InsertCharactersWithForeignKeys();
        //ReadCharactersWithInclude();
        UpdateForeignKeyOnly();
        DeleteRestrictedJob();
        DeleteUnusedJob();               // deletes Cleric (the S04 demonstrations work on Mage)
        InsertWithMissingForeignKeyIsRefused();

        // S03 - Many-to-many relationship (join entity)
        GivePowerToCharacter();

        // S04 - DbContext and change tracking: the same context is shared by the demonstrations,
        // so that its ChangeTracker accumulates the entities from one method to the next
        using (var context = new RpgDbContext())
        {
            RemoveMarksEntityAsDeleted(context);
            AttachDetachedEntity(context);
            ReadWithoutTracking(context);
            ReadWithTracking(context);
            LoadCollectionExplicitly(context);
        }
    }
    #endregion

    #region S01-S02 - EF Core basics
    /// <summary>
    /// No migration yet: the schema changed, so the database is rebuilt from the model.
    /// EnsureDeleted drops the database file, EnsureCreated builds the tables from OnModelCreating.
    /// </summary>
    private static void ResetDatabase()
    {
        using (var context = new RpgDbContext())
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }
    }

    /// <summary>Reference data: jobs and their skill modifiers (-5..+5).</summary>
    private static void SeedJobs()
    {
        jobRepository.Insert(new JobEntity
        {
            Name = "Warrior",
            Skills = new Skill { Athletics = 2, Intimidation = 1, Survival = 1, Arcana = -1 }
        }, User);
        jobRepository.Insert(new JobEntity
        {
            Name = "Mage",
            Skills = new Skill { Arcana = 2, History = 1, Insight = 1, Athletics = -1 }
        }, User);
        jobRepository.Insert(new JobEntity
        {
            Name = "Rogue",
            Skills = new Skill { Stealth = 2, Acrobatics = 1, SleightOfHand = 1, Persuasion = -1 }
        }, User);
        jobRepository.Insert(new JobEntity
        {
            Name = "Cleric",
            Skills = new Skill { Medicine = 2, Insight = 1, Persuasion = 1, Stealth = -1 }
        }, User);
    }

    /// <summary>Reference data: races and their characteristic modifiers (-5..+5).</summary>
    private static void SeedRaces()
    {
        raceRepository.Insert(new RaceEntity
        {
            Name = "Human",
            Characteristics = new Characteristic { Charisma = 1 }
        }, User);
        raceRepository.Insert(new RaceEntity
        {
            Name = "Elf",
            Characteristics = new Characteristic { Dexterity = 2, Constitution = -1 }
        }, User);
        raceRepository.Insert(new RaceEntity
        {
            Name = "Dwarf",
            Characteristics = new Characteristic { Constitution = 2, Charisma = -1 }
        }, User);
        raceRepository.Insert(new RaceEntity
        {
            Name = "Halfling",
            Characteristics = new Characteristic { Dexterity = 2, Strength = -1 }
        }, User);
    }

    /// <summary>Reading: GetAll, then LINQ to Objects (Select) on the list in memory.</summary>
    private static void ShowJobsAndRaces()
    {
        Console.WriteLine("Jobs : " + string.Join(", ", jobRepository.GetAll().Select(j => $"{j.Id}-{j.Name}")));
        Console.WriteLine("Races: " + string.Join(", ", raceRepository.GetAll().Select(r => $"{r.Id}-{r.Name}")));
        Pause();
    }
    #endregion

    #region S02-S03 - Constraints and one-to-many relationships
    /// <summary>A modifier outside -5..+5 is refused by the CHECK constraint of T_RACE.</summary>
    private static void CheckConstraintRefusesOutOfRangeModifier()
    {
        try
        {
            raceRepository.Insert(new RaceEntity { Name = "Giant", Characteristics = new Characteristic { Strength = 8 } }, User);
        }
        catch (DbUpdateException ex)
        {
            // The database refuses the row: EF Core wraps the SQLite error in a DbUpdateException
            Console.WriteLine("Giant refused: " + ex.InnerException?.Message);
            Pause();
        }
    }

    /// <summary>
    /// Characters: own values, the job and the race are given by their foreign key (JobId, RaceId),
    /// not by the navigation: only the Id of the job and of the race is needed.
    /// </summary>
    private static void InsertCharactersWithForeignKeys()
    {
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
            // with: copy of the struct, with some values changed
            Characteristics = Characteristic.All(10) with { Strength = 14, Wisdom = 12 },
            Skills = new Skill { Survival = 2, Perception = 1 }
        };
        characterRepository.Insert(aragorn, User);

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
        characterRepository.Insert(legolas, User);
    }

    /// <summary>
    /// Reading with the related data (Include in CharacterRepository.GetQuery):
    /// Job and Race are loaded, so the totals take their modifiers into account.
    /// </summary>
    private static void ReadCharactersWithInclude()
    {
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
        Pause();
    }

    /// <summary>Update: Legolas changes job. Only the foreign key is modified.</summary>
    private static void UpdateForeignKeyOnly()
    {
        var warrior = jobRepository.GetAll().First(j => j.Name == "Warrior");
        var toUpdate = characterRepository.GetAll().First(c => c.Name == "Legolas");

        toUpdate.JobId = warrior.Id;
        toUpdate.Job = null;  // the loaded navigation would otherwise contradict JobId
        toUpdate.Race = null;
        characterRepository.Update(toUpdate, User);

        Console.WriteLine($"After update: {characterRepository.GetById(toUpdate.Id)!.Job?.Name}");
        Pause();
    }

    /// <summary>Restrict: a job still used by a character cannot be deleted.</summary>
    private static void DeleteRestrictedJob()
    {
        // Without Include: if the characters of the job were tracked too, EF Core itself would refuse
        // the Remove (InvalidOperationException) before sending anything to the database
        var warrior = jobRepository.GetAll(allInclusive: false).First(j => j.Name == "Warrior");
        try
        {
            jobRepository.Delete(warrior, User);
            Console.WriteLine("Warrior deleted (unexpected)");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("Delete refused: " + ex.InnerException?.Message);
        }
        Pause();
    }

    /// <summary>An unused job can be deleted.</summary>
    private static void DeleteUnusedJob()
    {
        var cleric = jobRepository.GetAll().First(j => j.Name == "Cleric");
        Console.WriteLine("Cleric deleted: " + jobRepository.Delete(cleric, User));
        Pause();
    }

    /// <summary>A character pointing to a job that does not exist is refused by the database (FOREIGN KEY).</summary>
    private static void InsertWithMissingForeignKeyIsRefused()
    {
        var human = raceRepository.GetAll().First(r => r.Name == "Human");
        try
        {
            characterRepository.Insert(new CharacterEntity { Name = "Nobody", JobId = 999, RaceId = human.Id }, User);
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("Insert refused: " + ex.InnerException?.Message);
            Pause();
        }
    }
    #endregion

    #region S03 - Many-to-many relationship
    /// <summary>
    /// Many-to-many: a power is given to a character by inserting a row
    /// in the join table T_CHARACTERPOWER (CharacterId + PowerId).
    /// </summary>
    private static void GivePowerToCharacter()
    {
        var legolas = characterRepository.GetAll(allInclusive: false).First(c => c.Name == "Legolas");

        var power = new PowerEntity
        {
            Name = "Special power"
        };
        powerRepository.Insert(power, User);    // after SaveChanges, power.Id is known

        var characterPower = new CharacterPowerEntity
        {
            CharacterId = legolas.Id,
            PowerId = power.Id
        };
        characterPowerRepository.Insert(characterPower, User);
    }
    #endregion

    #region S04 - DbContext and change tracking
    /// <summary>
    /// Entity states: an entity read with a context is tracked (Unchanged).
    /// Remove only marks it as Deleted: nothing is sent to the database before SaveChanges,
    /// so Mage is still in the database when the context is disposed.
    /// </summary>
    private static void RemoveMarksEntityAsDeleted(RpgDbContext context)
    {
        var mage = jobRepository.GetQuery(context).First(j => j.Name == "Mage");

        Console.WriteLine("Mage state: " + context.Entry(mage));
        Console.WriteLine("Mage removed: " + context.Remove(mage));
        ShowTrackedEntries(context);
    }

    /// <summary>
    /// An entity read without tracking (or built with new) is Detached: the context ignores it.
    /// Attach makes the context track it, in the Unchanged state (no SQL is executed).
    /// </summary>
    private static void AttachDetachedEntity(RpgDbContext context)
    {
        // GetAll() without context: AsNoTracking, so Legolas is not tracked by any context
        var legolas = characterRepository.GetAll(allInclusive: false).First(c => c.Name == "Legolas");

        Console.WriteLine("Legolas state: " + context.Entry(legolas));
        Console.WriteLine("Legolas attached: " + context.Attach(legolas));
        Pause();
    }

    /// <summary>AsNoTracking: the entities read are not added to the ChangeTracker.</summary>
    private static void ReadWithoutTracking(RpgDbContext context)
    {
        Console.WriteLine("NO TRACKING");
        ShowTrackedEntries(context);

        foreach (var race in context.Set<RaceEntity>().AsNoTracking())
            Console.WriteLine(race.Name);

        ShowTrackedEntries(context);    // unchanged: no RaceEntity
        Pause();
    }

    /// <summary>Default behaviour: the entities read are added to the ChangeTracker (Unchanged).</summary>
    private static void ReadWithTracking(RpgDbContext context)
    {
        Console.WriteLine("WITH TRACKING");
        ShowTrackedEntries(context);

        foreach (var race in context.Set<RaceEntity>().ToList())
            Console.WriteLine(race.Name);

        ShowTrackedEntries(context);    // the four RaceEntity are now tracked

        // Forces a garbage collection (kept from the session demonstration)
        GC.Collect();
        Pause();
    }

    /// <summary>
    /// Explicit loading: Entry(...).Collection(...).Load() fills a navigation afterwards,
    /// on an entity already tracked by the context (to use when Include was not done).
    /// </summary>
    private static void LoadCollectionExplicitly(RpgDbContext context)
    {
        // Tracking query: if Legolas is already tracked (AttachDetachedEntity), the context
        // gives back the same instance (identity resolution), without its powers
        var legolas = context.Set<CharacterEntity>().First(c => c.Name == "Legolas");
        Console.WriteLine("Legolas powers: " + (legolas.Powers?.Count() ?? 0));

        context.Entry(legolas).Collection(x => x.Powers).Load();
        Console.WriteLine("Legolas powers: " + legolas.Powers?.Count());
        Pause();
    }
    #endregion

    #region Console helpers
    /// <summary>Waits for Enter, then clears the console (not possible when the output is redirected).</summary>
    private static void Pause()
    {
        Console.ReadLine();
        if (!Console.IsOutputRedirected)
            Console.Clear();
    }

    /// <summary>Lists the entities tracked by the context, with their state (Added, Unchanged, Modified, Deleted).</summary>
    private static void ShowTrackedEntries(RpgDbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries())
            Console.WriteLine(entry);
    }
    #endregion
}
