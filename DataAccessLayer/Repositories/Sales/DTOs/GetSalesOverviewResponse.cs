using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Sales.DTOs
{
    public sealed class GetSalesOverviewResponse
    {
        public SalesSummaryDto SalesAndCollections { get; set; }  
        public InstallmentsSummaryDto Installments { get; set; }   

        /// <summary>
        /// Top N overdue installments (optional widget).
        /// </summary>
        public List<OverdueInstallmentItemDto> TopOverdueInstallments { get; set; }  
    }
}
