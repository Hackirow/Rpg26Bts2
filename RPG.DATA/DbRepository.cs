using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{


    public abstract class DbRepository
    {
        public abstract void OnModelCreating(ModelBuilder modelBuilder);

        public static string GetTableName<E>() where E : class, IDbEntity
        {
            var className = typeof(E).Name;
            return "T_" + className.Replace("Entity", "").ToUpper();
        }

        public virtual string GetNavigationName<E>() where E : class, IDbEntity
        {
            var className = typeof(E).Name;
            var navName = className.Replace("Entity", "");
            if(navName.Last() == 's')
                return navName;
            else
                return navName + 's';
        }
    }

    public class DbRepository<E> : DbRepository where E : class, IDbEntity
    {

        /// <summary>
        /// Permet de redéfinir le mapping SQL de l'Entité associée au Repository
        /// </summary>
        /// <param name="modelBuilder"></param>
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<E>();
            entity.ToTable(GetTableName<E>());

            entity.HasKey(x => x.Id);

            var createdByProperty = entity.Property(e => e.CreatedBy);
            createdByProperty.IsRequired(true);

            var createdAtProperty = entity.Property(e => e.CreatedAt);
            createdAtProperty.IsRequired(true);

        }


        #region Read
        public virtual IQueryable<E> GetQuery(bool allInclusive = true)
        {
            using var context = new RpgDbContext();
            return context.Set<E>().AsQueryable();
        }


        /// <summary>
        /// Reads every row of the table. The context is closed on return:
        /// the entities are detached (no change tracking).
        /// </summary>
        public List<E> GetAll()
        => GetQuery().ToList();

        /// <summary>
        /// Reads one row by its primary key, null if it does not exist.
        /// </summary>
        public E? GetById(int id)
        => GetQuery().FirstOrDefault(e => e.Id == id);
        #endregion

        #region Write
        public virtual bool Insert(E entity, string user)
        {
            using var context = new RpgDbContext();

            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = user;

            context.Add(entity);
            return context.SaveChanges() == 1;
        }

        public virtual bool Update(E entity, string user)
        {
            using var context = new RpgDbContext();

            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = user;

            context.Update(entity);
            return context.SaveChanges() == 1;
        }

        public virtual bool Delete(E entity, string user)
        {
            using var context = new RpgDbContext();
            context.Remove(entity);
            return context.SaveChanges() == 1;
        }
        #endregion

    }
}