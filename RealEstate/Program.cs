using BusinessLayer.Apartment;
using BusinessLayer.Authentication;
using BusinessLayer.Building;
using BusinessLayer.Expense;
using BusinessLayer.Item;
using BusinessLayer.MaterialIssue;
using BusinessLayer.MaterialIssueItem;
using BusinessLayer.Person;
using BusinessLayer.Purchase;
using BusinessLayer.PurchaseInvoice;
using BusinessLayer.PurchaseInvoiceItem;
using BusinessLayer.Receipt;
using BusinessLayer.ReceiptAllocation;
using BusinessLayer.RentalContract;
using BusinessLayer.RentalInstallment;
using BusinessLayer.Report;
using BusinessLayer.SaleInstallment;
using BusinessLayer.Sales;
using BusinessLayer.SalesContract;
using BusinessLayer.Settings;
using BusinessLayer.SupplierPayment;
using BusinessLayer.SupplierPaymentAllocation;
using BusinessLayer.Users;
using DataAccessLayer;
using DataAccessLayer.Repositories.MaterialIssues;
using DataAccessLayer.Repositories.People;
using DataAccessLayer.Repositories.Purchases;
using DataAccessLayer.Repositories.Reports;
using DataAccessLayer.Repositories.SaleInstallments;
using DataAccessLayer.Repositories.Sales;
using DataAccessLayer.Repositories.Settings;
using DataAccessLayer.Repositories.User;
using DataAccessLayer.Repositories.Users;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PresentationLayer.Core;
using RealEstate.Buildings;
using RealEstate.Contracts;
using RealEstate.Dashboards;
using RealEstate.Expenses;
using RealEstate.Inventory;
using RealEstate.People;
using RealEstate.Reciepts;
using RealEstate.SupplierPayments;
using RepositoryLayer.Repositories.Apartments;
using RepositoryLayer.Repositories.Buildings;
using RepositoryLayer.Repositories.Expenses;
using RepositoryLayer.Repositories.Items;
using RepositoryLayer.Repositories.MaterialIssueItems; 
using RepositoryLayer.Repositories.PurchaseInvoiceItems;
using RepositoryLayer.Repositories.PurchaseInvoices;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.Receipts;
using RepositoryLayer.Repositories.RentalContracts;
using RepositoryLayer.Repositories.RentalInstallments;
using RepositoryLayer.Repositories.SaleInstallments;
using RepositoryLayer.Repositories.SalesContracts;
using RepositoryLayer.Repositories.SupplierPaymentAllocations;
using RepositoryLayer.Repositories.SupplierPayments;
using System.Configuration;
using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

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
             
            services.AddScoped<IApartmentRepository, ApartmentRepository>();
            services.AddScoped<IBuildingRepository, BuildingRepository>();
            services.AddScoped<IPersonRepository, PersonRepository>();
            services.AddScoped<IUserRepository, UserRepository>();  
            services.AddScoped<ISalesContractRepository, SalesContractRepository>();
            services.AddScoped<ISaleInstallmentRepository, SaleInstallmentRepository>();
            services.AddScoped<IRentalContractRepository, RentalContractRepository>();
            services.AddScoped<IRentalInstallmentRepository, RentalInstallmentRepository>();  
            services.AddScoped<IReceiptRepository, ReceiptRepository>(); 
            services.AddScoped<IReceiptAllocationRepository, ReceiptAllocationRepository>(); 
            services.AddScoped<IExpenseRepository, ExpenseRepository>(); 
            services.AddScoped<IItemRepository, ItemRepository>();  
            services.AddScoped<IPurchaseInvoiceRepository, PurchaseInvoiceRepository>();
            services.AddScoped<IPurchaseInvoiceItemRepository, PurchaseInvoiceItemRepository>();
            services.AddScoped<ISupplierPaymentRepository, SupplierPaymentRepository>();
            services.AddScoped<ISupplierPaymentAllocationRepository, SupplierPaymentAllocationRepository>(); 
            services.AddScoped<IMaterialIssueRepository, MaterialIssueRepository>();
            services.AddScoped<ISettingRepository,  SettingRepository>();
            services.AddScoped<IMaterialIssueItemRepository, MaterialIssueItemRepository>();
            services.AddScoped<IReportQuery, ReportQuery>();

            services.AddScoped<ISalesQuery,  SalesQuery>();
            services.AddScoped<IPurchasesQuery,  PurchasesQuery>();
            services.AddScoped<ISaleInstallmentQuery, SaleInstallmentQuery>();

            services.AddScoped<IApartmentService, ApartmentService>();
            services.AddScoped<IBuildingService, BuildingService>();
            services.AddScoped<IPersonService, PersonService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISalesContractService, SalesContractService>();
            services.AddScoped<ISaleInstallmentService, SaleInstallmentService>();
            services.AddScoped<IPurchaseService,  PurchaseService>(); 
            services.AddScoped<IRentalContractService, RentalContractService>();
            services.AddScoped<IRentalInstallmentService, RentalInstallmentService>();
            services.AddScoped<IReceiptService, ReceiptService>();
            services.AddScoped<IReceiptAllocationService, ReceiptAllocationService>();
            services.AddScoped<IExpenseService, ExpenseService>();
            services.AddScoped<ISettingService, SettingService>();
            services.AddScoped<IItemService, ItemService>(); 
            services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();
            services.AddScoped<IAuthenticationService,  AuthenticationService>();
            services.AddScoped<IPurchaseInvoiceItemService, PurchaseInvoiceItemService>();
            services.AddScoped<ISupplierPaymentService, SupplierPaymentService>();
            services.AddScoped<ISupplierPaymentAllocationService, SupplierPaymentAllocationService>();
            services.AddScoped<IMaterialIssueService, MaterialIssueService>();
            services.AddScoped<IMaterialIssueItemService, MaterialIssueItemService>();
            services.AddScoped<ISalesService,  SalesService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IDBManager,  DBManager>();

            //Forms
            services.AddTransient<frmLogin>(); 
            services.AddTransient<frmReportsCenter>(); 
            services.AddTransient<frmExpensesManagement>();
            services.AddTransient<frmMaterialIssue>();
            services.AddTransient<frmSaleInstallmentsManagement>();
            services.AddTransient<frmReportsCenter>();
            services.AddTransient<frmSalesContrantsManagement>();
            services.AddTransient<frmSupplierPaymentManagement>();
            services.AddTransient<frmRecieptsManagement>();
            services.AddTransient<frmInventoryStock>();
            services.AddTransient<frmPurchasesDashboard>();
            services.AddTransient<frmAddEditExpense>();
            services.AddTransient<frmBuildingProfitability>();
            services.AddTransient<frmBuildingDetails>();
            services.AddTransient<frmBuildingsManagement>();
            services.AddTransient<frmAddEditBuilding>();
            services.AddTransient<frmApartmentDetails>();
            services.AddTransient<frmApartmentsManagement>();
            services.AddTransient<frmAddEditApartment>();
            services.AddTransient<frmAddEditPerson>();
            services.AddTransient<frmPeopleManagement>();
            services.AddTransient<frmPersonDetails>();
            services.AddTransient<frmAddEditSaleContract>();

            services.AddScoped<IDbConnection>(sp => new SqlConnection(Configuration.GetConnectionString("RealEstateDb"))); 
            ServiceProvider = services.BuildServiceProvider();
        }
    }
}