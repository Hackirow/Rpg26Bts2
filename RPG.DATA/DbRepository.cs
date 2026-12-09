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


        public virtual bool Insert(E entity, string user)
        {
            var context = new RpgDbContext();

            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = user;

            context.Add(entity);
            return context.SaveChanges() == 1;
        }

        public virtual bool Update(E entity, string user)
        {
            var context = new RpgDbContext();

            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = user;

            context.Update(entity);
            return context.SaveChanges() == 1;
        }

        public virtual bool Delete(E entity, string user)
        {
            var context = new RpgDbContext();
            context.Remove(entity);
            return context.SaveChanges() == 1;
        }

    }
}