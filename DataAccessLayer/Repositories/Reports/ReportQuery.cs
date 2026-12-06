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

        public async Task<List<ApartmentStatusReportItemResponse>> GetApartmentStatusReportAsync(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId",DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = await _dbManager.ExecuteListAsync<ApartmentStatusReportItemResponse>("sp_GetApartmentStatusReport", parameters);
            return report;
        }

        public async Task<List<BuildingProfitabilityReportItemResponse>> GetBuildingProfitabilityReportAsync(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = await _dbManager.ExecuteListAsync<BuildingProfitabilityReportItemResponse>("sp_GetBuildingProfitabilityReport", parameters);
            return report;
        }

        public async Task<List<ItemMovementItemResponse>> GetItemMovementsReportAsync(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = await _dbManager.ExecuteListAsync<ItemMovementItemResponse>("sp_GetItemMovementsReport", parameters);
            return report;
        }

        public async Task<List<PurchaseInvoiceBalancesReportItemResponse>> GetPurchaseInvoiceBalancesReportAsync(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = await _dbManager.ExecuteListAsync<PurchaseInvoiceBalancesReportItemResponse>("sp_GetPurchaseInvoiceBalancesReport", parameters);
            return report;
        }

        public async Task<List<RentalInstallmentBalancesReportItemResponse>> GetRentalInstallmentBalancesReportAsync(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = await _dbManager.ExecuteListAsync<RentalInstallmentBalancesReportItemResponse>("sp_GetRentalInstallmentBalancesReport", parameters);
            return report;
        }
         

        public async Task<List<SalesContractBalancesReportItemResponse>> GetSalesContractBalancesReportAsync(GetReportRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId", DBNull.Value);
            }
            parameters.AddSQLParameter("@StartDate", request.StartDate);
            parameters.AddSQLParameter("@EndDate", request.EndDate);
            var report = await _dbManager.ExecuteListAsync<SalesContractBalancesReportItemResponse>("sp_GetSalesContractBalancesReport", parameters);
            return report;
        }


        public async Task<DataAccessLayer.DTOs.GetPeriodResponse?> GetReportPeriodAsync(GetReportPeriodRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            if (request.BuildingId.HasValue)
            {
                parameters.AddSQLParameter("@BuildingId", request.BuildingId);
            }
            else
            {
                parameters.AddSQLParameter("@BuildingId", DBNull.Value);
            }
            parameters.AddSQLParameter("@ReportType", request.ReportType);
            var period = await _dbManager.ExecuteObjectAsync<DataAccessLayer.DTOs.GetPeriodResponse>("sp_GetReportDateRange", parameters);
            return period;
        }
    }
}
