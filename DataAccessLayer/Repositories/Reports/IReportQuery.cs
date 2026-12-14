using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.Reports
{
    public interface IReportQuery
    {
        GetPeriodResponse? GetReportPeriod(GetReportPeriodRequest request);
        List<ApartmentStatusReportItemResponse> GetApartmentStatusReport(GetReportRequest request);
        List<BuildingProfitabilityReportItemResponse> GetBuildingProfitabilityReport(GetReportRequest request);
        List<ItemMovementItemResponse> GetItemMovementsReport(GetReportRequest request);
        List<PurchaseInvoiceBalancesReportItemResponse> GetPurchaseInvoiceBalancesReport(GetReportRequest request);
        List<RentalInstallmentBalancesReportItemResponse> GetRentalInstallmentBalancesReport(GetReportRequest request);
        List<SalesContractBalancesReportItemResponse> GetSalesContractBalancesReport(GetReportRequest request);
    }
}
