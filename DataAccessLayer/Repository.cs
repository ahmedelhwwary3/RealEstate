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
        public async Task AddAsync(T entity)
        {
            await Context.AddAsync(entity);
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

        public async Task<bool> CanConnectAsync()
        {
            try
            {
                return await Context.Database.CanConnectAsync();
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
         
        public async Task DeleteAsync(long Id)
        {
            var entity = await FindAsync(Id);
            if (entity != null)
                Context.Remove(entity);
        }

        public void Delete(T entity)
        {
            if (entity != null)
                Context.Remove(entity);
        }
         
        public async Task<T?> FindAsync(long Id)
        {
            return await Context.FindAsync<T>(Id);
        }

        public T? Find(long Id)
        {
            return Context.Find<T>(Id);
        }
         

        public EntityState GetEntityState(T entity)
        {
            return Context.Entry(entity).State;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await Context.SaveChangesAsync();
        } 
    }
}
