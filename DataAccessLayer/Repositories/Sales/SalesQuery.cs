using Dapper;
using DataAccessLayer.Repositories.Sales.DTOs; 
using System.Data;

namespace DataAccessLayer.Repositories.Sales
{
    public class SalesQuery : ISalesQuery
    {
        private readonly IDbConnection _cn;
        public SalesQuery(IDbConnection connection)
        {
            _cn = connection;
        }

        public async Task<GetSalesOverviewResponse> GetSalesOverviewAsync(GetSalesOverviewRequest filter)
        {
            if (_cn.State != ConnectionState.Open)
                _cn.Open();

            var result = await _cn.QueryMultipleAsync(
                   sql: "sp_GetSalesOverview",
                   param: filter,
                   commandType: CommandType.StoredProcedure);

            var salesAndCollections = await result.ReadFirstOrDefaultAsync<SalesSummaryDto>();
            var installments = await result.ReadFirstOrDefaultAsync<InstallmentsSummaryDto>(); 
            var topOverdueInstallments = (await result.ReadAsync<OverdueInstallmentItemDto>()).ToList();
            return new GetSalesOverviewResponse()
            { 
                Installments = installments,
                SalesAndCollections = salesAndCollections,
                TopOverdueInstallments = topOverdueInstallments
            };
        }
    }
}
