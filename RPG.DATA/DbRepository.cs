using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    /// <summary>
    /// Non generic base of every repository.
    /// It lets RpgDbContext treat all repositories the same way (each one maps its own entity)
    /// and holds the naming conventions shared by all entities.
    /// </summary>
    public abstract class DbRepository
    {
        #region Mapping
        /// <summary>
        /// Describes the SQL mapping of the repository's entity.
        /// Called by RpgDbContext.OnModelCreating, once per repository.
        /// </summary>
        public abstract void OnModelCreating(ModelBuilder modelBuilder);
        #endregion

        #region Naming conventions
        /// <summary>
        /// Table name convention: "T_" + class name without the "Entity" suffix, in upper case.
        /// Example: CharacterEntity => T_CHARACTER.
        /// Annotation equivalent (one per entity): [Table("T_CHARACTER")]
        /// </summary>
        public static string GetTableName<E>() where E : class, IDbEntity
        {
            var className = typeof(E).Name;
            return "T_" + className.Replace("Entity", "").ToUpper();
        }

        /// <summary>
        /// Collection navigation name convention: class name without the "Entity" suffix, in the plural.
        /// Example: CharacterEntity => Characters.
        /// </summary>
        public virtual string GetNavigationName<E>() where E : class, IDbEntity
        {
            var className = typeof(E).Name;
            var navName = className.Replace("Entity", "");
            if (navName.Last() == 's')
                return navName;
            else
                return navName + 's';
        }
        #endregion
    }

    /// <summary>
    /// Generic repository: mapping, reading and writing of the entity E.
    /// Each entity gets its own repository (JobRepository : DbRepository&lt;JobEntity&gt;...)
    /// which overrides OnModelCreating and, if needed, GetQuery (to add Include).
    /// Each method exists in two versions:
    /// - without context: the repository creates its own RpgDbContext;
    /// - with a context: the caller provides the RpgDbContext (and decides its lifetime).
    /// </summary>
    /// <typeparam name="E">Entity managed by the repository.</typeparam>
    public class DbRepository<E> : DbRepository where E : class, IDbEntity
    {
        #region Mapping
        /// <summary>
        /// Mapping shared by every entity: table name, primary key, required audit columns.
        /// A derived repository calls base.OnModelCreating(modelBuilder) and then adds its own rules.
        /// </summary>
        /// <param name="modelBuilder">Model under construction, given by RpgDbContext.OnModelCreating.</param>
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<E>();

            // Annotation equivalent: [Table("T_XXX")] on the class
            entity.ToTable(GetTableName<E>());

            // Annotation equivalent: [Key] on Id (useless here: "Id" is the convention)
            entity.HasKey(x => x.Id);

            // Annotation equivalent: [Required] on CreatedBy
            var createdByProperty = entity.Property(e => e.CreatedBy);
            createdByProperty.IsRequired(true);

            // Annotation equivalent: [Required] on CreatedAt (already required by convention: DateTime is not nullable)
            var createdAtProperty = entity.Property(e => e.CreatedAt);
            createdAtProperty.IsRequired(true);
        }
        #endregion

        #region Read
        // No GetQuery() without context: an IQueryable is executed later (ToList, First...),
        // so the method cannot dispose the context it would create. The caller would leave it
        // open forever (connection and ChangeTracker kept in memory).
        // Rule: the method that creates a context disposes it (using), after executing the query.

        /// <summary>
        /// Query on the table of E, on the context given by the caller.
        /// The entities read are tracked by this context (ChangeTracker).
        /// Overridden by the derived repositories to add their Include.
        /// </summary>
        /// <param name="context">Context used to run the query.</param>
        /// <param name="allInclusive">true: the related data is loaded too (Include defined by the derived repository).</param>
        public virtual IQueryable<E> GetQuery(RpgDbContext context, bool allInclusive = true)
        {
            return context.Set<E>().AsQueryable();
        }

        /// <summary>
        /// Reads every row of the table. The context is closed on return:
        /// the entities are detached (no change tracking).
        /// </summary>
        /// <param name="allInclusive">true: the related data is loaded too (Include defined by the derived repository).</param>
        public List<E> GetAll(bool allInclusive = true)
        {
            using var context = new RpgDbContext();
            // ToList executes the query while the context is still open
            return GetQuery(context, allInclusive).AsNoTracking().ToList();
        }

        /// <summary>Reads every row of the table with the given context: the entities are tracked by it.</summary>
        public List<E> GetAll(RpgDbContext context)
        => GetQuery(context).ToList();

        /// <summary>
        /// Reads one row by its primary key, null if it does not exist.
        /// </summary>
        public E? GetById(int id)
        {
            using var context = new RpgDbContext();
            return GetQuery(context).AsNoTracking().FirstOrDefault(e => e.Id == id);
        }

        /// <summary>Reads one row by its primary key with the given context, null if it does not exist.</summary>
        public E? GetById(RpgDbContext context, int id)
        => GetQuery(context).FirstOrDefault(e => e.Id == id);
        #endregion

        #region Write
        /// <summary>
        /// Inserts the entity with the given context: fills CreatedAt/CreatedBy, Add, then SaveChanges.
        /// After SaveChanges the Id generated by the database is written back into the entity.
        /// </summary>
        /// <returns>true if exactly one row was written.</returns>
        public virtual bool Insert(RpgDbContext context, E entity, string user)
        {
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = user;

            context.Add(entity);            // state: Added
            return context.SaveChanges() == 1;
        }

        /// <summary>Inserts the entity with a context created and disposed by the method.</summary>
        public bool Insert(E entity, string user)
        {
            using var context = new RpgDbContext();
            return Insert(context, entity, user);
        }

        /// <summary>
        /// Updates the entity with the given context: fills UpdatedAt/UpdatedBy, Update, then SaveChanges.
        /// Update attaches the entity in the Modified state: every column is written.
        /// </summary>
        /// <returns>true if exactly one row was written.</returns>
        public virtual bool Update(RpgDbContext context, E entity, string user)
        {
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = user;

            context.Update(entity);         // state: Modified
            return context.SaveChanges() == 1;
        }

        /// <summary>Updates the entity with a context created and disposed by the method.</summary>
        public bool Update(E entity, string user)
        {
            using var context = new RpgDbContext();
            return Update(context, entity, user);
        }

        /// <summary>
        /// Deletes the entity with the given context: Remove, then SaveChanges.
        /// A row still referenced by another one cannot be deleted (DeleteBehavior.Restrict).
        /// </summary>
        /// <returns>true if exactly one row was deleted.</returns>
        public virtual bool Delete(RpgDbContext context, E entity, string user)
        {
            context.Remove(entity);         // state: Deleted
            return context.SaveChanges() == 1;
        }

        /// <summary>Deletes the entity with a context created and disposed by the method.</summary>
        public bool Delete(E entity, string user)
        {
            using var context = new RpgDbContext();
            return Delete(context, entity, user);
        }
        #endregion
    }
}
