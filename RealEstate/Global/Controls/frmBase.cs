using BusinessLayer.Apartment;
using BusinessLayer.Building;
using BusinessLayer.Expense;
using BusinessLayer.Item;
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
using BusinessLayer.Users;
using DataAccessLayer.Repositories.Users.Enums;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Global.Controls
{
    public partial class frmBase : Form
    {
        protected readonly ISalesContractService _saleContractService;
        protected readonly ISettingService _settingsService;
        protected readonly IPurchaseService _purchaseService;
        protected readonly IExpenseService _expenseService;
        protected readonly IBuildingService _buildingService;
        protected readonly IApartmentService _apartmentService;
        protected readonly ISupplierPaymentService _supplierPaymentService;
        protected readonly ISalesService _salesService;
        protected readonly IPurchaseInvoiceItemService _purchaseInvoiceItemService;
        protected readonly IPurchaseInvoiceService _purchaseInvoiceService;
        protected readonly IItemService _itemService;
        protected readonly IPersonService _personService;
        protected readonly IReceiptService _receiptService;
        protected readonly IReceiptAllocationService _receiptAllocationService;
        protected readonly IUserService _userService;
        protected readonly IReportService _reportService;
        protected readonly IRentalInstallmentService _rentalInstallmentService;
        protected readonly IRentalContractService _rentalContractService;
        protected readonly ISaleInstallmentService _saleInstallmentService;
        public frmBase()
        {
            InitializeComponent();
            if (Program.ServiceProvider == null)
                return;

            _expenseService = Program.ServiceProvider.GetRequiredService<IExpenseService>();
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _apartmentService = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            _supplierPaymentService = Program.ServiceProvider.GetRequiredService<ISupplierPaymentService>();
            _salesService = Program.ServiceProvider.GetRequiredService<ISalesService>();
            _purchaseInvoiceItemService = Program.ServiceProvider.GetRequiredService<IPurchaseInvoiceItemService>();
            _purchaseInvoiceService = Program.ServiceProvider.GetRequiredService<IPurchaseInvoiceService>();
            _itemService = Program.ServiceProvider.GetRequiredService<IItemService>();
            _personService = Program.ServiceProvider.GetRequiredService<IPersonService>();
            _receiptService = Program.ServiceProvider.GetRequiredService<IReceiptService>();
            _receiptAllocationService = Program.ServiceProvider.GetRequiredService<IReceiptAllocationService>();
            _userService = Program.ServiceProvider.GetRequiredService<IUserService>();
            _reportService= Program.ServiceProvider.GetRequiredService<IReportService>();
            _purchaseService = Program.ServiceProvider.GetRequiredService<IPurchaseService>();
            _settingsService= Program.ServiceProvider.GetRequiredService<ISettingService>();
            _saleContractService = Program.ServiceProvider.GetRequiredService<ISalesContractService>();
            _rentalInstallmentService = Program.ServiceProvider.GetRequiredService<IRentalInstallmentService>();
            _rentalContractService = Program.ServiceProvider.GetRequiredService<IRentalContractService>();
            _saleInstallmentService = Program.ServiceProvider.GetRequiredService<ISaleInstallmentService>();

        }

        public void ShowDialogIfAdmin()
        {
            if (Session.User.UserType == enUserType.Employee)
            {
                MessageBox.Show(
                    Messages.NotPermittedText,
                    Messages.NotPermittedCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
              
            this.ShowDialog();
        }
    }
}
