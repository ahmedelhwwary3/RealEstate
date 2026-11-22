using Dapper;
using DataAccessLayer.Repositories.Purchases;
using DataAccessLayer.Repositories.Purchases.DTOs;
using System.Data;
using static System.Net.WebRequestMethods;

namespace DataAccessLayer.Repositories.Purchases
{
    public class PurchasesQuery : IPurchasesQuery
    {
        private readonly IDbConnection _cn;
        public PurchasesQuery(IDbConnection connection)
        {
            _cn = connection;
        }

        public async Task<GetPurchasesOverviewResponse> GetPurchaseOverviewAsync()
        {
            if (_cn.State == ConnectionState.Closed)
            {
                _cn.Open();
            }

            var result = await _cn.QueryMultipleAsync(
                sql: "sp_GetPurchasesOverview",
                commandType: CommandType.StoredProcedure);

            var purchasing=await result.ReadSingleAsync<PurchasingOverviewDto>();
            var supplier = await result.ReadSingleAsync<SupplierPaymentsOverviewDto>();  
            var inventory = await result.ReadSingleAsync<InventoryOverviewDto>();

            return new GetPurchasesOverviewResponse
            {
                InventoryOverview=inventory,
                PurchasingOverview=purchasing,
                SupplierPaymentsOverview=supplier
            };
        }
    }
}
