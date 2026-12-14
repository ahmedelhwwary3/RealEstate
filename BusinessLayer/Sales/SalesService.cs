using DataAccessLayer.Repositories.Sales;
using DataAccessLayer.Repositories.Sales.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLayer.Sales
{
    public class SalesService:ISalesService
    {
       private readonly ISalesQuery _query;
        public SalesService(ISalesQuery query)
        {
            _query = query;
        }

        public GetSalesOverviewResponse GetSalesOverview(GetSalesOverviewRequest request)
        {
            return _query.GetSalesOverview(request);
        }
    }
}
