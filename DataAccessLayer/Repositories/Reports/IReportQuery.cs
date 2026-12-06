using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports
{
    public interface IReportQuery
    {
        Task<GetPeriodResponse?> GetReportPeriodAsync(GetReportPeriodRequest request); 
        Task<List<ApartmentStatusReportItemResponse>> GetApartmentStatusReportAsync(GetReportRequest request);
        Task<List<BuildingProfitabilityReportItemResponse>> GetBuildingProfitabilityReportAsync(GetReportRequest request);
        Task<List<ItemMovementItemResponse>> GetItemMovementsReportAsync(GetReportRequest request);
        Task<List<PurchaseInvoiceBalancesReportItemResponse>> GetPurchaseInvoiceBalancesReportAsync(GetReportRequest request);
        Task<List<RentalInstallmentBalancesReportItemResponse>> GetRentalInstallmentBalancesReportAsync(GetReportRequest request);
        Task<List<SalesContractBalancesReportItemResponse>> GetSalesContractBalancesReportAsync(GetReportRequest request);
    }
}
