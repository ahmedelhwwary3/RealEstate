using BusinessLayer.Helpers;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.Buildings.DTOs;
using DataAccessLayer.Repositories.Buildings.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Items.Enums;
using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.People.Enums;
using DataAccessLayer.Repositories.Purchases.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users.Enums;
using RealEstate.Global.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RealEstate.Global.Extensions
{
    public static class DataGridViewExtensions
    {
        public static void SetCountFormat(this DataGridView grid, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                grid.Columns[columnName]
                    .DefaultCellStyle.Format = "N0";
            }
        }

        public static void SetDecimalFormat(this DataGridView grid, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                grid.Columns[columnName]
                    .DefaultCellStyle.Format = "N2";
            }
        }

        public static void SetEnumFormatting(this DataGridView dgv, DataGridViewCellFormattingEventArgs e)
        {
            string columnName = dgv.Columns[e.ColumnIndex].Name;

            // التشطيب اختياري في الداتابيز (NULL = لم يُحدد)
            if (columnName == nameof(ApartmentStatusReportItemResponse.FinishingType)
                && (e.Value == null || e.Value == DBNull.Value))
            {
                e.Value = "غير محدد";
                e.FormattingApplied = true;
                return;
            }

            if (e.Value == null || e.Value == DBNull.Value)
                return;

            switch (columnName)
            {
                case nameof(SearchUsersItemResponse.UserType):
                    SetEnumText(e, typeof(enUserType));
                    break;

                case nameof(ApartmentStatusReportItemResponse.BlockStatus):
                    SetEnumText(e, typeof(enBlockStatus));
                    break;

                case nameof(ApartmentStatusReportItemResponse.ConstructionStatus):
                    SetEnumText(e, typeof(enApartmentConstructionStatus));
                    break;

                case nameof(ApartmentStatusReportItemResponse.FinishingType):
                    SetEnumText(e, typeof(enFinishingType));
                    break;

                case nameof(ItemMovementItemResponse.Category):
                    SetEnumText(e, typeof(enItemCategory));
                    break;

                case nameof(ItemMovementItemResponse.Unit):
                    SetEnumText(e, typeof(enItemUnit));
                    break;

                case nameof(ItemMovementItemResponse.MovementType):
                    SetEnumText(e, typeof(enMovementType));
                    break;

                case nameof(SalesContractBalancesReportItemResponse.PaymentType):
                    SetEnumText(e, typeof(enSalePaymentType));
                    break;

                case nameof(ExpensesItemResponse.ExpenseCategory):
                    SetEnumText(e, typeof(enExpenseCategory));
                    break;

                case nameof(BuildingItemResponse.BuildingConstructionStatus):
                    SetEnumText(e, typeof(enBuildingConstructionStatus));
                    break;

                case nameof(ApartmentItemResponse.ApartmentBlockStatus):
                    SetEnumText(e, typeof(enBlockStatus));
                    break;

                case nameof(ApartmentItemResponse.ApartmentFinishingType):
                    SetEnumText(e, typeof(enFinishingType));
                    break;

                case nameof(ApartmentItemResponse.ApartmentConstructionStatus):
                    SetEnumText(e, typeof(enApartmentConstructionStatus));  
                    break;

                case nameof(ApartmentContractItemResponse.ContractType):
                    SetEnumText(e, typeof(enContractType)); 
                    break;

                case nameof(SearchPeopleItemResponse.PersonType):
                    SetEnumText(e, typeof(enPersonType));
                    break;

                case nameof(SaleContractItemResponse.SalePaymentType):
                    SetEnumText(e, typeof(enSalePaymentType));
                    break;

                case nameof(SaleContractInstallmentItemResponse.PaymentStatus):
                    SetEnumText(e, typeof(enInstallmentPaymentStatus));
                    break;

                case nameof(RentalContractItemResponse.RentalContractStatus):
                    SetEnumText(e, typeof(enRentalContractStatus));
                    break;


                case nameof(RentalContractInstallmentItemResponse.PayStatus):
                    SetEnumText(e, typeof(enInstallmentPaymentStatus));
                    break;

                case nameof(RentalInstallmentInPeriodItemResponse.PayingStatus):
                    SetEnumText(e, typeof(enInstallmentPaymentStatus));
                    break;

                case nameof(RecieptItemResponse.AllocationType):
                    SetEnumText(e, typeof(enReceiptAllocationType));
                    break;

                case nameof(InvoiceItemResponse.ItemCategory):
                    SetEnumText(e, typeof(enItemCategory));
                    break;

                case nameof(InvoiceItemResponse.ItemUnit):
                    SetEnumText(e, typeof(enItemUnit));
                    break;

                case nameof(ItemResponse.Item_Unit):
                    SetEnumText(e, typeof(enItemUnit));
                    break;

                case nameof(ItemResponse.Item_Category):
                    SetEnumText(e, typeof(enItemCategory));
                    break;

                case nameof(AvailableForIssueItemResponse.AvailableItemCategory): 
                    SetEnumText(e, typeof(enItemCategory));
                    break; 
            }

        }

        public static void SetEnumText(DataGridViewCellFormattingEventArgs e, Type enumType)
        {
            e.Value = ((Enum)Enum.ToObject(enumType, Convert.ToByte(e.Value))).GetDisplayName();
            e.FormattingApplied = true;
        }
    }
}
