using BusinessLayer.ActivityLogs;
using BusinessLayer.ApartmentHandovers;
using BusinessLayer.Apartments;
using BusinessLayer.Attachments;
using BusinessLayer.Authentication;
using BusinessLayer.BackupHistories;
using BusinessLayer.Buildings;
using BusinessLayer.CashTransactions;
using BusinessLayer.CompanyInformation;
using BusinessLayer.CustomerRefunds;
using BusinessLayer.DocumentSequences;
using BusinessLayer.ExpenseCategories;
using BusinessLayer.Expenses;
using BusinessLayer.FinancialReversals;
using BusinessLayer.FinishingTypes;
using BusinessLayer.Floors;
using BusinessLayer.InventoryMovements;
using BusinessLayer.ItemCategories;
using BusinessLayer.Items;
using BusinessLayer.ItemStockBalances;
using BusinessLayer.MaterialIssueItems;
using BusinessLayer.MaterialIssues;
using BusinessLayer.OtherIncomeCategories;
using BusinessLayer.OtherIncomes;
using BusinessLayer.People;
using BusinessLayer.PurchaseInvoiceItems;
using BusinessLayer.PurchaseInvoices;
using BusinessLayer.PurchaseReturnItems;
using BusinessLayer.PurchaseReturns;
using BusinessLayer.ReceiptAllocations;
using BusinessLayer.Receipts;
using BusinessLayer.RentalContracts;
using BusinessLayer.RentalDepositSettlements;
using BusinessLayer.RentalInstallments;
using BusinessLayer.RentalRentIncreases;
using BusinessLayer.SaleAdditionalPayments;
using BusinessLayer.SaleInstallments;
using BusinessLayer.SalesContracts;
using BusinessLayer.SupplierPaymentAllocations;
using BusinessLayer.SupplierPayments;
using BusinessLayer.Suppliers;
using BusinessLayer.SystemSettings;
using BusinessLayer.UnitsOfMeasure;
using BusinessLayer.Users;
using BusinessLayer.VwInventoryStocks;
using BusinessLayer.VwSupplierBalances;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PresentationLayer.AddLogin;
using RealEstate.Dashboard;
using RepositoryLayer.Repositories.ActivityLogs;
using RepositoryLayer.Repositories.ApartmentHandovers;
using RepositoryLayer.Repositories.Apartments;
using RepositoryLayer.Repositories.Attachments;
using RepositoryLayer.Repositories.BackupHistories;
using RepositoryLayer.Repositories.Buildings;
using RepositoryLayer.Repositories.CashTransactions;
using RepositoryLayer.Repositories.CompanyInformation;
using RepositoryLayer.Repositories.CustomerRefunds;
using RepositoryLayer.Repositories.DocumentSequences;
using RepositoryLayer.Repositories.ExpenseCategories;
using RepositoryLayer.Repositories.Expenses;
using RepositoryLayer.Repositories.FinancialReversals;
using RepositoryLayer.Repositories.FinishingTypes;
using RepositoryLayer.Repositories.Floors;
using RepositoryLayer.Repositories.InventoryMovements;
using RepositoryLayer.Repositories.ItemCategories;
using RepositoryLayer.Repositories.Items;
using RepositoryLayer.Repositories.ItemStockBalances;
using RepositoryLayer.Repositories.MaterialIssueItems;
using RepositoryLayer.Repositories.MaterialIssues;
using RepositoryLayer.Repositories.OtherIncomeCategories;
using RepositoryLayer.Repositories.OtherIncomes;
using RepositoryLayer.Repositories.People;
using RepositoryLayer.Repositories.PurchaseInvoiceItems;
using RepositoryLayer.Repositories.PurchaseInvoices;
using RepositoryLayer.Repositories.PurchaseReturnItems;
using RepositoryLayer.Repositories.PurchaseReturns;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.Receipts;
using RepositoryLayer.Repositories.RentalContracts;
using RepositoryLayer.Repositories.RentalDepositSettlements;
using RepositoryLayer.Repositories.RentalInstallments;
using RepositoryLayer.Repositories.RentalRentIncreases;
using RepositoryLayer.Repositories.SaleAdditionalPayments;
using RepositoryLayer.Repositories.SaleInstallments;
using RepositoryLayer.Repositories.SalesContracts;
using RepositoryLayer.Repositories.SupplierPaymentAllocations;
using RepositoryLayer.Repositories.SupplierPayments;
using RepositoryLayer.Repositories.Suppliers;
using RepositoryLayer.Repositories.SystemSettings;
using RepositoryLayer.Repositories.UnitsOfMeasure;
using RepositoryLayer.Repositories.Users;
using RepositoryLayer.Repositories.VwInventoryStocks;
using RepositoryLayer.Repositories.VwSupplierBalances;
using System.Configuration;

namespace RealEstate
{
    internal static class Program
    {
        public static IConfiguration Configuration { get; private set; } = null!;
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
        private static void ConfigureAppSettings()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ConfigureServices();
            ConfigureAppSettings();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new frmLogin());
        }
        private static void ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddDbContext<RealEstateDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("RealEstateDb"))
                    .LogTo(Console.WriteLine)
                    .EnableSensitiveDataLogging());

            //Settings are setup for 1 time over the application lifetime, so we can use singleton for them 

            // Repositories
            services.AddScoped<IApartmentRepository, ApartmentRepository>();
            services.AddScoped<IBuildingRepository, BuildingRepository>();
            services.AddScoped<IPersonRepository, PersonRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFinishingTypeRepository, FinishingTypeRepository>();
            services.AddScoped<IDocumentSequenceRepository, DocumentSequenceRepository>();
           
            services.AddScoped<ISalesContractRepository, SalesContractRepository>();
            services.AddScoped<ISaleInstallmentRepository, SaleInstallmentRepository>();
            services.AddScoped<IRentalContractRepository, RentalContractRepository>();
            services.AddScoped<IRentalInstallmentRepository, RentalInstallmentRepository>();
            services.AddScoped<IRentalRentIncreaseRepository, RentalRentIncreaseRepository>();
            services.AddScoped<IApartmentHandoverRepository, ApartmentHandoverRepository>();
            services.AddScoped<IRentalDepositSettlementRepository, RentalDepositSettlementRepository>();
            
            services.AddScoped<IReceiptRepository, ReceiptRepository>();
            services.AddScoped<ISaleAdditionalPaymentRepository, SaleAdditionalPaymentRepository>();
            services.AddScoped<IReceiptAllocationRepository, ReceiptAllocationRepository>();
            
            services.AddScoped<IExpenseCategoryRepository, ExpenseCategoryRepository>();
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<IOtherIncomeCategoryRepository, OtherIncomeCategoryRepository>();
            services.AddScoped<IOtherIncomeRepository, OtherIncomeRepository>();
            services.AddScoped<ICustomerRefundRepository, CustomerRefundRepository>();
            services.AddScoped<ICashTransactionRepository, CashTransactionRepository>();
            services.AddScoped<IFinancialReversalRepository, FinancialReversalRepository>();
           
            services.AddScoped<ISupplierRepository, SupplierRepository>();
            services.AddScoped<IItemCategoryRepository, ItemCategoryRepository>();
            services.AddScoped<IUnitOfMeasureRepository, UnitOfMeasureRepository>();
            services.AddScoped<IItemRepository, ItemRepository>();
            services.AddScoped<IItemStockBalanceRepository, ItemStockBalanceRepository>();
           
            services.AddScoped<IPurchaseInvoiceRepository, PurchaseInvoiceRepository>();
            services.AddScoped<IPurchaseInvoiceItemRepository, PurchaseInvoiceItemRepository>();
            services.AddScoped<ISupplierPaymentRepository, SupplierPaymentRepository>();
            services.AddScoped<ISupplierPaymentAllocationRepository, SupplierPaymentAllocationRepository>();
            services.AddScoped<IPurchaseReturnRepository, PurchaseReturnRepository>();
            services.AddScoped<IPurchaseReturnItemRepository, PurchaseReturnItemRepository>();
            services.AddScoped<IInventoryMovementRepository, InventoryMovementRepository>();
            services.AddScoped<IMaterialIssueRepository, MaterialIssueRepository>();
            services.AddScoped<IMaterialIssueItemRepository, MaterialIssueItemRepository>();

            services.AddScoped<IAttachmentRepository, AttachmentRepository>();
            services.AddScoped<IActivityLogRepository, ActivityLogRepository>();
            services.AddScoped<IBackupHistoryRepository, BackupHistoryRepository>();

            services.AddScoped<ISystemSettingRepository, SystemSettingRepository>();
            services.AddScoped<IFloorRepository, FloorRepository>();
            services.AddScoped<IVwInventoryStockRepository, VwInventoryStockRepository>();
            services.AddScoped<IVwSupplierBalanceRepository, VwSupplierBalanceRepository>();
            services.AddScoped<ICompanyInformationRepository, CompanyInformationRepository>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();


            // Business Services
            services.AddScoped<IApartmentService, ApartmentService>();
            services.AddScoped<IBuildingService, BuildingService>();
            services.AddScoped<IPersonService, PersonService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IFinishingTypeService, FinishingTypeService>();
            services.AddScoped<IDocumentSequenceService, DocumentSequenceService>();

            services.AddScoped<ISalesContractService, SalesContractService>();
            services.AddScoped<ISaleInstallmentService, SaleInstallmentService>();
            services.AddScoped<IRentalContractService, RentalContractService>();
            services.AddScoped<IRentalInstallmentService, RentalInstallmentService>();
            services.AddScoped<IRentalRentIncreaseService, RentalRentIncreaseService>();
            services.AddScoped<IApartmentHandoverService, ApartmentHandoverService>();
            services.AddScoped<IRentalDepositSettlementService, RentalDepositSettlementService>();

            services.AddScoped<IReceiptService, ReceiptService>();
            services.AddScoped<ISaleAdditionalPaymentService, SaleAdditionalPaymentService>();
            services.AddScoped<IReceiptAllocationService, ReceiptAllocationService>();

            services.AddScoped<IExpenseCategoryService, ExpenseCategoryService>();
            services.AddScoped<IExpenseService, ExpenseService>();
            services.AddScoped<IOtherIncomeCategoryService, OtherIncomeCategoryService>();
            services.AddScoped<IOtherIncomeService, OtherIncomeService>();
            services.AddScoped<ICustomerRefundService, CustomerRefundService>();
            services.AddScoped<ICashTransactionService, CashTransactionService>();
            services.AddScoped<IFinancialReversalService, FinancialReversalService>();

            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IItemCategoryService, ItemCategoryService>();
            services.AddScoped<IUnitOfMeasureService, UnitOfMeasureService>();
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<IItemStockBalanceService, ItemStockBalanceService>();

            services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();
            services.AddScoped<IPurchaseInvoiceItemService, PurchaseInvoiceItemService>();
            services.AddScoped<ISupplierPaymentService, SupplierPaymentService>();
            services.AddScoped<ISupplierPaymentAllocationService, SupplierPaymentAllocationService>();
            services.AddScoped<IPurchaseReturnService, PurchaseReturnService>();
            services.AddScoped<IPurchaseReturnItemService, PurchaseReturnItemService>();
            services.AddScoped<IInventoryMovementService, InventoryMovementService>();
            services.AddScoped<IMaterialIssueService, MaterialIssueService>();
            services.AddScoped<IMaterialIssueItemService, MaterialIssueItemService>();

            services.AddScoped<IAttachmentService, AttachmentService>();
            services.AddScoped<IActivityLogService, ActivityLogService>();
            services.AddScoped<IBackupHistoryService, BackupHistoryService>();

            services.AddScoped<ISystemSettingService, SystemSettingService>();
            services.AddScoped<IFloorService, FloorService>();
            services.AddScoped<IVwInventoryStockService, VwInventoryStockService>();
            services.AddScoped<IVwSupplierBalanceService, VwSupplierBalanceService>();
            services.AddScoped<ICompanyInformationService, CompanyInformationService>();

            //Forms
            services.AddTransient<frmLogin>();
            services.AddTransient<frmMainDashboard>();
            ServiceProvider = services.BuildServiceProvider();
        }
    }
}