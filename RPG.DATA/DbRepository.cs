using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{


    public abstract class DbRepository
    {
        public abstract void OnModelCreating(ModelBuilder modelBuilder);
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
            var className = typeof(E).Name;

            var tableName = "T_"+ className.Replace("Entity","").ToUpper();
            entity.ToTable(tableName);

            entity.HasKey(x => x.Id);

            var createdByProperty = entity.Property(e => e.CreatedBy);
            createdByProperty.IsRequired(true);

            var createdAtProperty = entity.Property(e => e.CreatedAt);
            createdAtProperty.IsRequired(true);

        }


        /// <summary>
        /// Reads every row of the table. The context is closed on return:
        /// the entities are detached (no change tracking).
        /// </summary>
        public virtual List<E> GetAll()
        {
            using var context = new RpgDbContext();
            return context.Set<E>().ToList();
        }

        /// <summary>
        /// Reads one row by its primary key, null if it does not exist.
        /// </summary>
        public virtual E? GetById(int id)
        {
            using var context = new RpgDbContext();
            return context.Set<E>().Find(id);
        }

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

    }
}