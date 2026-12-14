using Azure.Core;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore; 

namespace DataAccessLayer
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected RealEstateDbContext Context;

        public Repository(RealEstateDbContext context)
        {
            Context = context;
        }
        public void Add(T entity)
        {
            Context.Add(entity);
        }

        public bool CanConnect()
        {
            try
            {
                return Context.Database.CanConnect();
            }
            catch
            {
                return false;
            }
        }

        public void ChangeAutoDetectChangesStatus(bool enabled = false)
        {
            Context.ChangeTracker.AutoDetectChangesEnabled = enabled;
        }
         
        public void Delete(long Id)
        {
            var entity = Find(Id);
            if (entity != null)
                Context.Remove(entity);
        }

        public void Delete(T entity)
        {
            if (entity != null)
                Context.Remove(entity);
        }
         
        public T? Find(long Id)
        {
            return Context.Find<T>(Id);
        }

         

        public EntityState GetEntityState(T entity)
        {
            return Context.Entry(entity).State;
        }

        public int SaveChanges()
        {
            return Context.SaveChanges();
        } 
    }
}
