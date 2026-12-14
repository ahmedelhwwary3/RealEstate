using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.SaleInstallments
{
    public interface ISaleInstallmentQuery
    {
        List<SearchSaleInstallmentItemResponse> SearchInstallmentsBySaleContractId(SearchSaleInstallmentsRequest request);
    }
}
