using Dapper;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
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

        public GetPurchasesOverviewResponse GetPurchaseOverview()
        {
            if (_cn.State == ConnectionState.Closed)
            {
                _cn.Open();
            }

            var result = _cn.QueryMultiple(
                sql: "sp_GetPurchasesOverview",
                commandType: CommandType.StoredProcedure);

            var purchasing=result.ReadSingle<PurchasingOverviewDto>();
            var supplier = result.ReadSingle<SupplierPaymentsOverviewDto>();
            var inventory = result.ReadSingle<InventoryOverviewDto>();

            return new GetPurchasesOverviewResponse
            {
                InventoryOverview=inventory,
                PurchasingOverview=purchasing,
                SupplierPaymentsOverview=supplier
            };
        }

        public List<PurchasedItemResponse> SearchItems(SearchPurchasedItemsRequest request)
        {
            if (_cn.State == ConnectionState.Closed)
            {
                _cn.Open();
            }

            var result = _cn.Query<PurchasedItemResponse>(
                sql: "SP_GetPurchasedItems",
                commandType: CommandType.StoredProcedure,
                param: request);

            return result.ToList();
        }

        public List<PurchaseInvoicesItemResponse> SearchPurchaseInvoices(SearchPurchaseInvoicesRequest request)
        {
            if (_cn.State == ConnectionState.Closed)
            {
                _cn.Open();
            }

            var result = _cn.Query<PurchaseInvoicesItemResponse>(
                sql: "sp_SearchPurchaseInvoices",
                commandType: CommandType.StoredProcedure,
                param:request);

            return result.ToList(); 
        }
    }
}
