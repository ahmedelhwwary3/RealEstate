

using DataAccessLayer.Repositories.Sales.DTOs;

namespace DataAccessLayer.Repositories.Sales
{
    public interface ISalesQuery
    {
        Task<GetSalesOverviewResponse> GetSalesOverviewAsync(GetSalesOverviewRequest request);
    }
}
