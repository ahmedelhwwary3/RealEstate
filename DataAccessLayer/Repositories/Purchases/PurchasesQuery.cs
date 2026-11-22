using Dapper;
using DataAccessLayer.Repositories.Purchases; 
using System.Data;

namespace DataAccessLayer.Repositories.Purchases
{
    public class PurchasesQuery : IPurchasesQuery
    {
        private readonly IDbConnection _cn;
        public PurchasesQuery(IDbConnection connection)
        {
            _cn = connection;
        } 
    }
}
