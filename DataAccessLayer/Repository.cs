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

        public async Task DeleteAsync(int Id)
        {
            var entity = await FindAsync(Id);
            if (entity != null)
                Context.Remove(entity);
        }

        public async Task DeleteAsync(long Id)
        {
            var entity = await FindAsync(Id);
            if (entity != null)
                Context.Remove(entity);
        }

        public void DeleteAsync(T entity)
        {
            if (entity != null)
                Context.Remove(entity);
        }

        public async Task<bool> ExistsAsync(int Id)
        {
            return await Context.Set<T>()
                .AnyAsync(e => EF.Property<int>(e, "Id") == Id);
        }

        public async Task<T?> FindAsync(int Id)
        {
            return await Context.FindAsync<T>(Id);
        }

        public async Task<T?> FindAsync(long Id)
        {
            return await Context.FindAsync<T>(Id);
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
