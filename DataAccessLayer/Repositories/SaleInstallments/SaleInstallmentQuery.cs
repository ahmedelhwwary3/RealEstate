using DataAccessLayer.Helpers;
using DataAccessLayer.Repositories.Reports.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.SaleInstallments
{
    public class SaleInstallmentQuery:ISaleInstallmentQuery
    {
        private readonly IDBManager _dbManager;
        public SaleInstallmentQuery(IDBManager dbManager)
        {
            _dbManager = dbManager;
        }
         
        public List<SearchSaleInstallmentItemResponse> SearchInstallmentsBySaleContractId(SearchSaleInstallmentsRequest request)
        {
            var parameters = new HashSet<SqlParameter>();
            parameters.AddSQLParameter("@BuildingOrApartmentId", request.BuildingId.HasValue ? request.BuildingId : DBNull.Value);
            parameters.AddSQLParameter("@SearchText", !string.IsNullOrEmpty(request.SearchText) ? request.SearchText : DBNull.Value);
            parameters.AddSQLParameter("@InstallmentStatus", request.InstallmentStatus.HasValue ? request.InstallmentStatus : DBNull.Value);

            parameters.AddSQLParameter("@MinDate", request.MinDate);
            parameters.AddSQLParameter("@MaxDate", request.MaxDate);
            var report = _dbManager.ExecuteList<SearchSaleInstallmentItemResponse>("sp_GetSaleInstallments", parameters);
            return report;
        }
    }
}
