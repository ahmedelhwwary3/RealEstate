using DataAccessLayer.Repositories.Sales.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Sales
{
    public interface ISalesService
    {
        Task<GetSalesOverviewResponse> GetSalesOverviewAsync(GetSalesOverviewRequest request);
    }
}
