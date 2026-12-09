using RPG.DATA;

public class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        var context = new RpgDbContext();
        context.Database.EnsureCreated();


        Console.WriteLine("Nb de perso a la génération de la DB : "+context.Set<CharacterEntity>().Count());

        var character = new CharacterEntity();
        character.Name = "Aragorn";
        character.HpMax = 100;
        character.HpActual = 100;
        character.Energy = 100;

        character.CreatedAt = DateTime.Now;
        character.CreatedBy = "HUMAIN";


        context.Add(character);

        character = new CharacterEntity();
        character.Name = "Legolas";
        character.HpMax = 100;
        character.HpActual = 100;
        character.Energy = 100;

        character.CreatedAt = DateTime.Now;
        character.CreatedBy = "ELFE";

        context.Add(character);

        Console.WriteLine("Nb de perso après l'ajout d'Aragorn et Legolas: " + context.Set<CharacterEntity>().Count());

        context.SaveChanges();

        Console.WriteLine("Nb de perso après SaveChanges : " + context.Set<CharacterEntity>().Count());

        context = new RpgDbContext();

        Console.WriteLine("Nb de perso après recréation du context : " + context.Set<CharacterEntity>().Count());

        Console.WriteLine("Les perso en DB");
        foreach (var c in context.Set<CharacterEntity>().ToList())
        {
            Console.WriteLine($"{c.Id} - {c.Name}");
        }
        var aragornList = context.Set<CharacterEntity>().Where(i => i.Name == "Aragorn").ToList();
        context.RemoveRange(aragornList);
        context.SaveChanges();

        Console.WriteLine("Les perso en DB après la purge des Aragorn");
        foreach (var c in context.Set<CharacterEntity>().ToList())
        {
            Console.WriteLine($"{c.Id} - {c.Name}");
        }

        Console.ReadLine();
    }
}