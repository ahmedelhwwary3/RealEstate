using DataAccessLayer.Repositories.Sales.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLayer.Sales
{
    public interface ISalesService
    {
        GetSalesOverviewResponse GetSalesOverview(GetSalesOverviewRequest request);
    }
}
