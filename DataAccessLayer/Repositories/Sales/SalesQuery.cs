using Dapper;
using DataAccessLayer.Helpers;
using DataAccessLayer.Repositories.Reports.DTOs;
using DataAccessLayer.Repositories.Sales.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DataAccessLayer.Repositories.Sales
{
    public class SalesQuery : ISalesQuery
    {
        #region Dapper
        //private readonly IDbConnection _cn;
        //public SalesQuery(IDbConnection connection)
        //{
        //    _cn = connection;
        //}

        //public async Task<GetSalesOverviewResponse> GetSalesOverviewAsync(GetSalesOverviewRequest filter)
        //{
        //    if (_cn.State != ConnectionState.Open)
        //        _cn.Open();

        //    var result = await _cn.QueryMultipleAsync(
        //           sql: "sp_GetSalesOverview",
        //           param: filter,
        //           commandType: CommandType.StoredProcedure);

        //    var salesAndCollections = await result.ReadFirstOrDefaultAsync<SalesSummaryDto>();
        //    var installments = await result.ReadFirstOrDefaultAsync<InstallmentsSummaryDto>(); 
        //    var topOverdueInstallments = (await result.ReadAsync<OverdueInstallmentItemDto>()).ToList();
        //    return new GetSalesOverviewResponse()
        //    { 
        //        Installments = installments,
        //        SalesAndCollections = salesAndCollections,
        //        TopOverdueInstallments = topOverdueInstallments
        //    };
        //} 
        #endregion

        private readonly IDBManager _dbManager;
        public SalesQuery(IDBManager dbManager)
        {
            _dbManager = dbManager;
        }
          
        public async Task<GetSalesOverviewResponse> GetSalesOverviewAsync(GetSalesOverviewRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId", DBNull.Value);
            } 
            var report = await _dbManager.ExecuteMultipleObjectAsync<GetSalesOverviewResponse>("sp_GetSalesOverview", parameters);
            return report;
        }
    }
}
