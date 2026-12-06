using Azure.Core;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Reports;
using DataAccessLayer.Repositories.Reports.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Report
{
    public class ReportService : IReportService
    {
        private readonly IReportQuery _query;
        public ReportService(IReportQuery repo)
        {
            _query = repo;
        }

        public async Task<List<ApartmentStatusReportItemResponse>> GetApartmentStatusReportAsync(GetReportRequest request)
        {
            return await _query.GetApartmentStatusReportAsync(request);
        }

        public async Task<List<BuildingProfitabilityReportItemResponse>> GetBuildingProfitabilityReportAsync(GetReportRequest request)
        {
            return await _query.GetBuildingProfitabilityReportAsync(request);
        }

        public async Task<List<ItemMovementItemResponse>> GetItemMovementReportAsync(GetReportRequest request)
        {
            return await _query.GetItemMovementsReportAsync(request);
        }

        public async Task<List<PurchaseInvoiceBalancesReportItemResponse>> GetPurchaseInvoiceBalancesReportAsync(GetReportRequest request)
        {
            return await _query.GetPurchaseInvoiceBalancesReportAsync(request);
        }
         
        public async Task<GetPeriodResponse?> GetReportPeriodAsync(GetReportPeriodRequest request)
        {
            return await _query.GetReportPeriodAsync(request);
        }

        public async Task<List<RentalInstallmentBalancesReportItemResponse>> GetRentalInstallmentBalancesReportAsync(GetReportRequest request)
        {
            return await _query.GetRentalInstallmentBalancesReportAsync(request);
        }


        public async Task<List<SalesContractBalancesReportItemResponse>> GetSalesContractBalancesReportAsync(GetReportRequest request)
        {
            return await _query.GetSalesContractBalancesReportAsync(request);
        }
    }
}
