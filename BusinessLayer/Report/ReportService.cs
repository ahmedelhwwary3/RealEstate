using Azure.Core;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Reports;
using DataAccessLayer.Repositories.Reports.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLayer.Report
{
    public class ReportService : IReportService
    {
        private readonly IReportQuery _query;
        public ReportService(IReportQuery repo)
        {
            _query = repo;
        }

        public List<ApartmentStatusReportItemResponse> GetApartmentStatusReport(GetReportRequest request)
        {
            return _query.GetApartmentStatusReport(request);
        }

        public List<BuildingProfitabilityReportItemResponse> GetBuildingProfitabilityReport(GetReportRequest request)
        {
            return _query.GetBuildingProfitabilityReport(request);
        }

        public List<ItemMovementItemResponse> GetItemMovementReport(GetReportRequest request)
        {
            return _query.GetItemMovementsReport(request);
        }

        public List<PurchaseInvoiceBalancesReportItemResponse> GetPurchaseInvoiceBalancesReport(GetReportRequest request)
        {
            return _query.GetPurchaseInvoiceBalancesReport(request);
        }
         
        public GetPeriodResponse? GetReportPeriod(GetReportPeriodRequest request)
        {
            return _query.GetReportPeriod(request);
        }

        public List<RentalInstallmentBalancesReportItemResponse> GetRentalInstallmentBalancesReport(GetReportRequest request)
        {
            return _query.GetRentalInstallmentBalancesReport(request);
        }


        public List<SalesContractBalancesReportItemResponse> GetSalesContractBalancesReport(GetReportRequest request)
        {
            return _query.GetSalesContractBalancesReport(request);
        }
    }
}
