using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Repositories.Reports.DTOs;
using Microsoft.Data.SqlClient; 

namespace DataAccessLayer.Repositories.Reports
{
    public class ReportQuery : IReportQuery
    {
        private readonly IDBManager _dbManager;
        public ReportQuery(IDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public List<ApartmentStatusReportItemResponse> GetApartmentStatusReport(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId",DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = _dbManager.ExecuteList<ApartmentStatusReportItemResponse>("sp_GetApartmentStatusReport", parameters);
            return report;
        }

        public List<BuildingProfitabilityReportItemResponse> GetBuildingProfitabilityReport(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = _dbManager.ExecuteList<BuildingProfitabilityReportItemResponse>("sp_GetBuildingProfitabilityReport", parameters);
            return report;
        }

        public List<ItemMovementItemResponse> GetItemMovementsReport(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = _dbManager.ExecuteList<ItemMovementItemResponse>("sp_GetItemMovementsReport", parameters);
            return report;
        }

        public List<PurchaseInvoiceBalancesReportItemResponse> GetPurchaseInvoiceBalancesReport(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = _dbManager.ExecuteList<PurchaseInvoiceBalancesReportItemResponse>("sp_GetPurchaseInvoiceBalancesReport", parameters);
            return report;
        }

        public List<RentalInstallmentBalancesReportItemResponse> GetRentalInstallmentBalancesReport(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = _dbManager.ExecuteList<RentalInstallmentBalancesReportItemResponse>("sp_GetRentalInstallmentBalancesReport", parameters);
            return report;
        }
         

        public List<SalesContractBalancesReportItemResponse> GetSalesContractBalancesReport(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = _dbManager.ExecuteList<SalesContractBalancesReportItemResponse>("sp_GetSalesContractBalancesReport", parameters);
            return report;
        }


        public DataAccessLayer.DTOs.GetPeriodResponse? GetReportPeriod(GetReportPeriodRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingOrApartmentId", DBNull.Value);
            }
            parameters.AddSQLParameter("@ReportType", request.ReportType);
            var period = _dbManager.ExecuteObject<DataAccessLayer.DTOs.GetPeriodResponse>("sp_GetReportDateRange", parameters);
            return period;
        }
    }
}
