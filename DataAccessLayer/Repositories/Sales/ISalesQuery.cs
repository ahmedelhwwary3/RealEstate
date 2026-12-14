

using DataAccessLayer.Repositories.Sales.DTOs;

namespace DataAccessLayer.Repositories.Sales
{
    public interface ISalesQuery
    {
        GetSalesOverviewResponse GetSalesOverview(GetSalesOverviewRequest request);
    }
}
