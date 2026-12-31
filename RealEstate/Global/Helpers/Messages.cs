using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RealEstate.Global.Helpers
{
    public class Messages
    {
        public const string ItemNotFound = "الصنف غير موجود.";
        public const string RefundedDepositAmount = "المسترد من التأمين";
        public const string AddDepositSettlementReceipt = "إيصال تسوية تأمين إيجار";
        public const string AddReceipt = "إضافة إيصال تحصيل";
        public const string ApartmentAreaNotFound = "تعذر العثور على مساحة الشقة.";
        public const string FloorsCount = "عدد الأدوار";
        public const string RestartRequiredCaption = "تأكيد إعادة تشغيل البرنامج";
        public const string RestartRequired = "هل تريد إغلاق البرنامج الآن لتفعيل الإعدادات الجديدة؟";
        public const string UnitCostAverage = "متوسط تكلفة الوحدة";
        public const string MaterialsMustBeSelected = "يجب اختيار مواد للصرف";
        public const string SelectApartment_Optional = "اختر الشقة (اختياري)";
        public const string IssueDate = "تاريخ الصرف";
        public const string AddItem = "إضافة صنف";
        public const string EditItem = "تعديل صنف";
        public const string SupplierName = "اسم المورد";
        public const string SupplierId = "المورد Id";
        public const string TotalCost = "إجمالي التكلفة";
        public const string PurchaseDate = "تاريخ الشراء";
        public const string InvoiceNumber = "رقم الفاتورة";
        public const string ConfirmDeleteInvoiceWithPaymentsText = "هل أنت متأكد من حذف هذه الفاتورة بمدفوعاتها من النظام؟";
        public const string ConfirmDeactivateItemText = "هل أنت متأكد من تعطيل هذا الصنف؟";
        public const string ConfirmActivateItemText = "هل أنت متأكد من تنشيط هذا الصنف؟";
        public const string PurchaseUnitCostMin = "أقل  سعر للوحدة";
        public const string PurchaseUnitCostMax = "أعلى  سعر للوحدة";
        public const string PurchaseUnitCostAvg = "متوسط سعر الوحدة"; 
        public const string MaterialIssuedItemsQuantity = "كمية الأصناف المصروفة";
        public const string InventoryStockQuantity = "كمية المخزون الحالي";
        public const string ConfirmDeleteItemText = "هل أنت متأكد من حذف هذا الصنف من النظام؟"; 
        public const string ConfirmDeletePaymentText = "هل أنت متأكد من تعطيل هذه الدفعة؟";
        public const string SupplierPaymentId = "الدفعة Id";
        public const string PurchaseInvoicesNotFoundText = "فواتير الدفع غير موجودة.";
        public const string PurchaseInvoiceMustBeSelected = "يحب تحديد فاتورة الشراء.";
        public const string PaymentDate = "تاريخ الدفع";
        public const string TotalInvoiceDueAmount = "إجمالي الفاتورة";
        public const string DiscountAmount = "مبلغ الخصم";
        public const string AdditionalCosts = "تكاليف إضافية";
        public const string EmptyInvoiceText = "الفاتورة فارغة.";
        public const string EmptyInvoiceCaption = "فاتورة فارغة";
        public const string Select="اختيار";
        public const string UnitCost = "تكلفة الوحدة";
        public const string Quantity = "الكمية";
        public const string InvalidUnitCost = "وحدة غير صحيحة";
        public const string InvalidQuantity = "كمية غير صحيحة";
        public const string Warning = "تحذير";
        public const string InvalidNumber = "رقم غير صحيح";
        public const string Category = "التصنيف";
        public const string Unit = "الوحدة";
        public const string ItemName = "اسم العنصر";
        public const string SupplierInvoiceNumber = "رقم فاتورة المورد";
        public const string InvoiceDate = "تاريخ الفاتورة";
        public const string ItemsCount = "عدد الأصناف";
        public const string TotalItemsQuantity = "إجمالي الكميات";
        public const string TotalPaid = "إجمالي المدفوع";  
        public const string ReceiptNotFoundText = "إيصال الدفع غير موجود.";
        public const string DownPayment = "المقدم";
        public const string AmountCanNotExceedRemaining = "المبلغ لا يمكن أن يكون أكبر من المتبقي.";
        public const string ReceiptAllocationId = "الإيصال Id";
        public const string ReceiptNumber = "رقم الإيصال";
        public const string RecieptDate = "تاريخ الإيصال";
        public const string AllocationType = "نوع الإيصال";
        public const string AllRecieptTypes = "كل أنواع الوصولات";
        public const string PeriodStartDate = "تاريخ بداية الفترة";
        public const string PeriodEndDate = "تاريخ نهاية الفترة";
        public const string FirstDueDateCannotBeLessThanStartDate = "تاريخ استحقاق أول دفعة لا يمكن أن يكون قبل تاريخ بداية العقد"; 
        public const string StartDateCannotBeLessThanContractDate = "تاريخ بداية العقد لا يمكن أن يكون قبل تاريخ تحرير العقد";
        public const string RentalContractNotFoundText = "عقد الإيجار  غير موجود";
        public const string AddRentalContract = "إضافة عقد إيجار";
        public const string EditRentalContract = "تعديل عقد الإيجار";
        public const string AllRentalContractStatuses = "كل حالات عقد الإيجار";
        public const string ContractStatus = "حالة العقد";
        public const string RentalContractId = "عقد الإيجار Id";
        public const string MonthlyInstallmentsCount = "عدد الأقساط";
        public const string RentAmount = "قيمة الإيجار";
        public const string SecurityDeposit = "مبلغ التأمين";
        public const string EndDate = "تاريخ نهاية العقد";
        public const string StartDate = "تاريخ بداية العقد";
        public const string AlternatePhoneAndPhoneAreIdentcal = "يجب أن يكون الرقم الأساسي مختلف عن الرقم البديل";
        public const string InvalidPhoneNumber = "رقم الهاتف فير صحيح";
        public const string SaleContractId = "العقد Id";
        public const string DueDate = "تاريخ الاستحقاق";
        public const string AllPaymentStatuses = "كل حالات الدفع";
        public const string PaymentStatus = "حالة الدفع";
        public const string InstallmentNumber = "رقم القسط";
        public const string DueAmount = "المبلغ المستحق";
        public const string DownPaymentCanNotBeNegative = "المقدم يجب أن يكون أكبر من يساوي صفر.";
        public const string InvalidArea = "المساحة غير صحيحة";
        public const string DownPaymentMustBeLessThenContractAmount = "المقدم يجب أن يكون أقل من قيمة العقد.";
        public const string ApartmentMustBeSelected = "يحب تحديد الشقة في العقد";
        public const string EditSaleContract = "تعديل عقد البيع";
        public const string AddSaleContract = "إضافة عقد البيع";
        public const string SaleContractNotFoundText = "هذا العقد غير موجود";
        public const string PersonId = "الشخص Id";
        public const string AllSalePaymentTypes = "كل أنواع السداد";
        public const string ConfirmDeleteRentalContractText = 
            "هل أنت متأكد من حذف عقد الإيجار؟ سيتم حذف جميع الأقساط ووصولات الدفع المرتبطة بهذا العقد، ولا يمكن التراجع عن هذا الإجراء.";
        public const string ConfirmDeleteSaleContractText =
      "هل أنت متأكد من حذف عقد البيع؟ سيتم حذف جميع الأقساط ووصولات الدفع المرتبطة بهذا العقد، ولا يمكن التراجع عن هذا الإجراء.";
        public const string RemainingAmount = "المتبقي للدفع";
        public const string PaidAmount = "إجمالي المدفوع";
        public const string SalePaymentType = "نوع السداد";
        public const string CustomerName = "اسم العميل";
        public const string ContractPrice = "قيمة العقد";
        public const string AddPerson = "إضافة شخص";
        public const string UpdatePerson = "تعديل شخص";
        public const string NationalIdNotUnique = "يوجد شخص بالفعل يحمل نفس الرقم القومي";
        public const string PersonNotFoundText = "هذا الشخص غير موجود";
        public const string PersonType = "نوع الشخص";
        public const string AlternatePhone = "رقم الهاتف البديل";
        public const string NationalId = "الرقم القومي";
        public const string Phone = "رقم الهاتف";
        public const string AllPersonTypes = "كل أنواع الأشخاص";
        public const string ContractType = "نوع العقد";
        public const string Notes = "الملاحظات";
        public const string ContractDate = "تاريخ العقد";
        public const string ApartmentNotFoundText = "الشقة غير موجودة";
        public const string EditApartment = "تعديل شقة";
        public const string AddApartment = "إضافة شقة";
        public const string AllFinishingTypes = "كل أنواع التشطيب";
        public const string BuildingsNotFoundText = "لا يوجد مباني في النظام";
        public const string AllUserTypes = "كل أنواع المستخدمين";
        public const string Area = "المساحة";
        public const string RoomsCount = "عدد الغرف";
        public const string BathroomsCount = "عدد الحمامات";
        public const string FinishingType = "نوع التشطيب";
        public const string BlockStatus = "حالة الحجب";
        public const string BlockReason = "سبب الحجب";
        public const string CreatedAt = "تاريخ الإضافة";

        public const string AllConstructionStatuses = "كل حالات الإنشاء";
        public const string AllBlockStatuses = "كل حالات الحجب";
        public const string AllApartments = "كل الشقق";
        public const string AllStatuses = "كل حالات النشاط";
        public const string CreatedDate = "تاريخ الإنشاء";
        public const string FullName = "الاسم بالكامل";
        public const string Status = "الحالة";
        public const string UserType = "نوعية المستخدم";
        public const string Username = "اسم الحساب";

        public const string Address = "العنوان";
        public const string BuildingName = "اسم العمارة";
        public const string ConstructionStatus = "حالة البناء";
        public const string IsActive = "نشطة";
        public const string ApartmentsCount = "عدد الشقق";
        public const string MaterialIssuesCount = "عدد أذونات الصرف";
        public const string ExpensesAmount = "إجمالي المصروفات";
        public const string ConstructionDate = "تاريخ الإنشاء";
        public const string Inactive = "غير نشط"; 
        public const string Active = "نشط";
        public const string Employee = "الموظف";
        public const string Admin = "المدير";
        public const string All = "الكل";

        public const string UnDefined = "غير محدد";
        public const string AddExpense = "إضافة مصروف"; 
        public const string EditExpense = "تعديل مصروف";
        public const string AddBuilding = "إضافة مبنى";
        public const string EditBuilding = "تعديل مبنى";

        public const string AmountMustBePositive = "المبلغ يجب أن يكون أكبر من صفر";

        public const string ExpensesCategory = "نوع المصروف";
        public const string ExpenseDate = "تاريخ المصروف"; 
        public const string Description = "البيان";
        public const string Amount = "المبلغ";
        public const string Loss = "الخسارة";

        public const string BuildingProfitability = "ربحية المباني";
        public const string ApartmentStatus = "حالة الشقق";
        public const string ItemMovement = "الأصناف";
        public const string SalesContractBalances = "أرصدة عقود البيع";
        public const string RentalInstallmentBalances = "أرصدة أقساط الإيجار";
        public const string PurchaseInvoiceBalances = "أرصدة فواتير الشراء";


        public const string ApartmentStatusReportBuildingNameText = "اسم العمارة";
        public const string FloorNumber = "رقم الدور";
        public const string ApartmentNumber = "رقم الشقة";
        public const string ApartmentStatusReportBlockStatusText = "حالة الحظر";
        public const string ApartmentStatusReportConstructionStatusText = "حالة الإنشاء";
        public const string ApartmentStatusReportIsActiveText = "نشطة";
        public const string ApartmentStatusReportAreaText = "المساحة";
        public const string ApartmentStatusReportRoomsCountText = "عدد الغرف";
        public const string ApartmentStatusReportBathroomsCountText = "عدد الحمامات";
        public const string ApartmentStatusReportFinishingTypeText = "نوع التشطيب";
        public const string ApartmentStatusReportCreatedAtText = "تاريخ الإنشاء";


        public const string BuildingProfitabilityReportBuildingNameText = "اسم العمارة";
        public const string BuildingProfitabilityReportTransactionDateText = "تاريخ التقرير";
        public const string BuildingProfitabilityReportSalesCollectedText = "متحصلات البيع";
        public const string BuildingProfitabilityReportRentCollectedText = "متحصلات الإيجار";
        public const string BuildingProfitabilityReportMaterialsCostText = "تكلفة المواد";
        public const string BuildingProfitabilityReportExpensesTotalText = "إجمالي المصروفات";
        public const string BuildingProfitabilityReportProfitText = "صافي الربح";


        public const string ItemMovementReportMovementTypeText = "نوع الحركة";
        public const string ItemMovementReportTransactionDateText = "التاريخ";
        public const string ItemMovementReportItemNameText = "اسم الصنف";
        public const string ItemMovementReportCategoryText = "التصنيف";
        public const string ItemMovementReportUnitText = "الوحدة";
        public const string ItemMovementReportBuildingNameText = "المبنى";
        public const string ItemMovementReportApartmentNumberText = "الشقة";
        public const string ItemMovementReportQuantityText = "الكمية";
        public const string ItemMovementReportTotalCostText = "التكلفة";


        public const string PurchaseInvoiceBalancesReportInvoiceDateText = "تاريخ الفاتورة";
        public const string PurchaseInvoiceBalancesReportSupplierNameText = "اسم المورد";
        public const string PurchaseInvoiceBalancesReportSupplierInvoiceNumberText = "رقم فاتورة المورد";
        public const string PurchaseInvoiceBalancesReportSubTotalText = "الإجمالي قبل الخصم";
        public const string PurchaseInvoiceBalancesReportDiscountAmountText = "الخصم";
        public const string PurchaseInvoiceBalancesReportAdditionalCostsText = "مصاريف إضافية";
        public const string PurchaseInvoiceBalancesReportTotalAmountText = "إجمالي الفاتورة";
        public const string PurchaseInvoiceBalancesReportPaidAmountText = "المبلغ المدفوع";
        public const string PurchaseInvoiceBalancesReportRemainingAmountText = "المبلغ المتبقي";


        public const string RentalInstallmentBalancesReportBuildingNameText = "اسم العمارة";
        public const string RentalInstallmentBalancesReportApartmentNumberText = "رقم الشقة";
        public const string RentalInstallmentBalancesReportCustomerNameText = "اسم العميل";
        public const string RentalInstallmentBalancesReportCustomerPhoneText = "رقم الهاتف";
        public const string RentalInstallmentBalancesReportInstallmentNumberText = "رقم القسط";
        public const string RentalInstallmentBalancesReportPeriodStartDateText = "بداية الفترة";
        public const string RentalInstallmentBalancesReportPeriodEndDateText = "نهاية الفترة";
        public const string RentalInstallmentBalancesReportDueDateText = "تاريخ الاستحقاق";
        public const string RentalInstallmentBalancesReportAmountText = "قيمة القسط";
        public const string RentalInstallmentBalancesReportPaidAmountText = "المبلغ المدفوع";
        public const string RentalInstallmentBalancesReportRemainingAmountText = "المبلغ المتبقي";
        public const string RentalInstallmentBalancesReportIsOverdueText = "متأخر";


        public const string SalesContractBalancesReportContractDateText = "تاريخ العقد";
        public const string SalesContractBalancesReportBuildingNameText = "اسم العمارة";
        public const string SalesContractBalancesReportApartmentNumberText = "رقم الشقة";
        public const string SalesContractBalancesReportCustomerNameText = "اسم العميل";
        public const string SalesContractBalancesReportCustomerPhoneText = "رقم الهاتف";
        public const string SalesContractBalancesReportPaymentTypeText = "نوع السداد";
        public const string SalesContractBalancesReportContractPriceText = "قيمة العقد";
        public const string SalesContractBalancesReportDownPaymentText = "مقدم التعاقد";
        public const string SalesContractBalancesReportDownPaymentPaidText = "المقدم المدفوع";
        public const string SalesContractBalancesReportInstallmentsTotalText = "إجمالي الأقساط";
        public const string SalesContractBalancesReportInstallmentsPaidText = "الأقساط المدفوعة";
        public const string SalesContractBalancesReportTotalPaidText = "إجمالي المدفوع";
        public const string SalesContractBalancesReportRemainingAmountText = "المبلغ المتبقي";
        public const string SalesContractBalancesReportIsCompletedText = "مكتمل السداد";

        public const string InvalidDateRangeText = "تاريخ البداية يجب أن يكون أصغر من أو يساوي تاريخ النهاية.";
        public const string InvalidDateRangeCaption = "نطاق تواريخ غير صحيح";

        public const string NotAvailable = "غير متاح";
        public const string AllBuildings = "كل المباني"; 

        public const string AllCategories = "كل الإصناف";
        public const string ConfirmDeactivateUserText = "هل أنت متأكد من تعطيل هذا المستخدم؟";
        public const string ConfirmDeactivateApartmentText = "هل أنت متأكد من تعطيل هذه الشقة؟";
        public const string ConfirmActivateApartmentText = "هل أنت متأكد من تعطيل هذه الشقة؟";
        public const string ConfirmDeactivateCaption = "تأكيد التعطيل";
        public const string ConfirmDeactivateBuildingText = "هل أنت متأكد من تعطيل هذا المبنى؟";   

        public const string ConfirmActivateUserText = "هل أنت متأكد من تفعيل هذا المستخدم؟";
        public const string ConfirmActivateBuildingText = "هل أنت متأكد من تفعيل هذا المبنى؟";
        public const string ConfirmActivateCaption = "تأكيد تفعيل المستخدم"; 

        public const string Deactivate = "تعطيل";
        public const string Activate = "تنشيط";
        public const string UpdateUser = "تعديل مستخدم";
        public const string AddUser = "إضافة مستخدم";
        public const string ConfirmDeleteExpenseText = "هل أنت متأكد من حذف هذا المصروف؟"; 
        public const string ConfirmDeleteUserText = "هل أنت متأكد من حذف هذا المستخدم من النظام؟";
        public const string PasswordPattern = "كلمة السر يجب أن تكون على الأقل 6 أحرف إلى 20 حرف";
        public const string PasswordsNotMatching = "كلمتا السر غير متطابقتان";
        public const string UserNotFoundText = "هذا المستخدم غير موجود"; 
        public const string ExpenseNotFoundText = "هذا المصروف غير موجود";  
        public const string BuildingNotFoundText = "هذا المبنى غير موجود";
        public const string ConfirmExitAppText = "هل أنت متأكد من رغبتك في إغلاق البرنامج؟";
        public const string ConfirmExitAppCaption = "تأكيد إغلاق البرنامج";
        public const string NotPermittedText = "هذا الحساب ليس لديه صلاحية";
        public const string NotPermittedCaption = "غير مسموح";
        public const string ConfirmDeleteCaption = "تأكيد حذف";
        public const string ConfirmDeletePersonText = "هل أنت متأكد من حذف هذا الشخص من النظام؟";
        public const string Login = "تسجيل دخول";
        public const string NotFoundCaption = "غير موجود"; 
        public const string RequiredField = "هذا الحقل مطلوب";  
        public const string SuccessCaption = "نجح";
        public const string FailCaption = "فشل";
    }
}
