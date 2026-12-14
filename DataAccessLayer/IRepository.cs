using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer
{
    public interface IRepository<T> where T : class
    { 
        T? Find(long Id);
        void Delete(T entity);
        void Delete(long Id);
        void Add(T entity);
        int SaveChanges();
        EntityState GetEntityState(T entity);
        void ChangeAutoDetectChangesStatus(bool enabled = false);
        bool CanConnect();
    }
}
