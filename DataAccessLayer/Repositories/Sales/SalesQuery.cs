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

        //public GetSalesOverviewResponse GetSalesOverview(GetSalesOverviewRequest filter)
        //{
        //    if (_cn.State != ConnectionState.Open)
        //        _cn.Open();

        //    var result = _cn.QueryMultiple(
        //           sql: "sp_GetSalesOverview",
        //           param: filter,
        //           commandType: CommandType.StoredProcedure);

        //    var salesAndCollections = result.ReadFirstOrDefault<SalesSummaryDto>();
        //    var installments = result.ReadFirstOrDefault<InstallmentsSummaryDto>();
        //    var topOverdueInstallments = (result.Read<OverdueInstallmentItemDto>()).ToList();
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
          
        public GetSalesOverviewResponse GetSalesOverview(GetSalesOverviewRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId.HasValue?request.BuildingId: DBNull.Value);
            var report = _dbManager.ExecuteMultipleObject<GetSalesOverviewResponse>("sp_GetSalesOverview", parameters);
            return report;
        }
    }
}
