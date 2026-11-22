using DataAccessLayer.Repositories.Sales;
using DataAccessLayer.Repositories.Sales.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Sales
{
    public class SalesService:ISalesService
    {
       private readonly ISalesQuery _query;
        public SalesService(ISalesQuery query)
        {
            _query = query;
        }

        public async Task<GetSalesOverviewResponse> GetSalesOverviewAsync(GetSalesOverviewRequest request)
        {
            return await _query.GetSalesOverviewAsync(request);
        }
    }
}
