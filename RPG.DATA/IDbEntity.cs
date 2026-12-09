namespace RPG.DATA
{
    public interface IDbEntity
    {
        int Id { get; set; }

        DateTime CreatedAt { get; set; }
        string CreatedBy { get; set; }

        DateTime? UpdatedAt { get; set; }
        string? UpdatedBy { get; set; }
    }

    public interface IDbCarac : IDbEntity
    {
        Characteristic Characteristics { get; set; }
    }

    public interface IDbSkills : IDbEntity
    {
        Skills Skills { get; set; }
    }
}
