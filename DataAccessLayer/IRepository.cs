using Microsoft.EntityFrameworkCore; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IRepository<T> where T : class
    {
        Task<T?> FindAsync(int Id);
        Task<T?> FindAsync(long Id);
        Task DeleteAsync(int Id);
        void DeleteAsync(T entity);
        Task DeleteAsync(long Id);
        Task AddAsync(T entity);
        Task<Boolean> ExistsAsync(int Id);
        Task<int> SaveChangesAsync(); 
        EntityState GetEntityState(T entity);
        void ChangeAutoDetectChangesStatus(bool enabled = false);
        Task<bool> CanConnectAsync();
        bool CanConnect();
    }
}
