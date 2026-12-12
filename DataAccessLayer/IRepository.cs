using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IRepository<T> where T : class
    { 
        Task<T?> FindAsync(long Id);
        T? Find(long Id); 
        void Delete(T entity);
        Task DeleteAsync(long Id);
        Task AddAsync(T entity); 
        Task<int> SaveChangesAsync(); 
        EntityState GetEntityState(T entity);
        void ChangeAutoDetectChangesStatus(bool enabled = false);
        Task<bool> CanConnectAsync();
        bool CanConnect();
    }
}
