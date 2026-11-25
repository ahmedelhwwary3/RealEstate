using BusinessLayer.Building;
using BusinessLayer.Sales;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Sales.DTOs;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic;
using RealEstate.Contracts;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.Reciepts; 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace RealEstate.Dashboards
{
    public partial class frmSalesDashboard : frmBase
    {
        private ISalesService _salesService;
        private IBuildingService _buildingService;
        GetSalesOverviewRequest _filter;
        public frmSalesDashboard()
        {
            InitializeComponent();
            _salesService = Program.ServiceProvider.GetRequiredService<ISalesService>();
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            if (_salesService == null || _buildingService == null)
                return;
        }

        private async void frmSalesDashboard_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
            _filter = new GetSalesOverviewRequest();
            await FillBuildingsInCombobox();
            await SearchSalesAsync(_filter);
        }

        private void SetDefaultValues()
        {
            //1. contracts 
            lblCashContractsPercent.Text = Messages.NotAvailable;
            lblInstallmentContractsPercent.Text = Messages.NotAvailable;

            lblCashContractsValue.Text = Messages.NotAvailable;
            lblCashContractsCount.Text = Messages.NotAvailable;

            lblTotalContractsCount.Text = Messages.NotAvailable;
            lblTotalContractsValue.Text = Messages.NotAvailable;

            lblInstallmentContractsCount.Text = Messages.NotAvailable;
            lblInstallmentContractsValue.Text = Messages.NotAvailable;
            //2. collections   
            lblCollectionRate.Text = Messages.NotAvailable;
            lblCollectedInstallments.Text = Messages.NotAvailable;
            lblDownPaymentCollection.Text = Messages.NotAvailable;
            lblRemainingCollection.Text = Messages.NotAvailable;
            lblTotalCollected.Text = Messages.NotAvailable;

            //3. installments
            lblTotalInstallmentsCount.Text = Messages.NotAvailable;
            lblPaidnstallmentsCount.Text = Messages.NotAvailable;
            lblUnpaidInstallmentsCount.Text = Messages.NotAvailable;
            lblOverdueInstallmentsCount.Text = Messages.NotAvailable;

            lblTotalInstallmentsValue.Text = Messages.NotAvailable;
            lblPaidInstallmentsValue.Text = Messages.NotAvailable;
            lblUnpaidInstallmentsValue.Text = Messages.NotAvailable;
            lblOverdueInstallmentsValue.Text = Messages.NotAvailable;

            lblUnpaidInstallmentsPercent.Text = Messages.NotAvailable;
            lblOverdueInstallmentsPercent.Text = Messages.NotAvailable;
            lblPaidInstallmentsPercent.Text = Messages.NotAvailable;

            lblTotalContractsPercent.Text = Messages.NotAvailable;
            lblTotalInstallmentsPercent.Text = Messages.NotAvailable;
        }

        private async Task FillBuildingsInCombobox()
        {
            var buildings = await _buildingService.GetBuildingsLookUpAsync();

            buildings.Insert(0, new LookupDTO
            {
                Id = null,
                Name = Messages.AllBuildings
            });

            cbBuildings.DataSource = buildings;
            cbBuildings.DisplayMember = nameof(LookupDTO.Name);
            cbBuildings.ValueMember = nameof(LookupDTO.Id);
            cbBuildings.SelectedIndex = 0;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private async Task SearchSalesAsync(GetSalesOverviewRequest filter)
        {
            var sales = await _salesService.GetSalesOverviewAsync(filter);
            //1. contracts 
            lblCashContractsPercent.Text = sales.SalesAndCollections.CashValuePercentage.ToPercentageString();
            lblInstallmentContractsPercent.Text = sales.SalesAndCollections.InstallmentValuePercentage.ToPercentageString();

            lblCashContractsValue.Text = sales.SalesAndCollections.CashContractsValue.ToString("N0");
            lblCashContractsCount.Text = sales.SalesAndCollections.CashContractsCount.ToString();

            lblTotalContractsCount.Text = sales.SalesAndCollections.ContractsCount.ToString();
            lblTotalContractsValue.Text = sales.SalesAndCollections.TotalContractsValue.ToString("N0");

            lblInstallmentContractsCount.Text = sales.SalesAndCollections.InstallmentContractsCount.ToString();
            lblInstallmentContractsValue.Text = sales.SalesAndCollections.InstallmentContractsValue.ToString("N0");
            //2. collections  
            lblCollectionRate.Text = sales.SalesAndCollections.CollectionRate.ToPercentageString();
            lblRemainingCollection.Text = sales.SalesAndCollections.TotalRemaining.ToString("N0");
            lblDownPaymentCollection.Text = sales.SalesAndCollections.DownPaymentCollected.ToString("N0");
            lblCollectedInstallments.Text = sales.SalesAndCollections.InstallmentsCollected.ToString("N0");
            lblTotalCollected.Text = sales.SalesAndCollections.TotalCollected.ToString("N0");

            //3. installments
            lblTotalInstallmentsCount.Text = sales.Installments.TotalInstallmentsCount.ToString();
            lblPaidnstallmentsCount.Text = sales.Installments.PaidInstallmentsCount.ToString();
            lblUnpaidInstallmentsCount.Text = sales.Installments.UnpaidInstallmentsCount.ToString();
            lblOverdueInstallmentsCount.Text = sales.Installments.OverdueInstallmentsCount.ToString();

            lblTotalInstallmentsValue.Text = sales.Installments.TotalInstallmentsAmount.ToString("N0");
            lblPaidInstallmentsValue.Text = sales.Installments.PaidInstallmentsAmount.ToString("N0");
            lblUnpaidInstallmentsValue.Text = sales.Installments.RemainingInstallmentsAmount.ToString("N0");
            lblOverdueInstallmentsValue.Text = sales.Installments.OverdueInstallmentsAmount.ToString("N0");

            lblUnpaidInstallmentsPercent.Text = sales.Installments.RemainingInstallmentsPercentage.ToPercentageString();
            lblOverdueInstallmentsPercent.Text = sales.Installments.OverduePercentage.ToPercentageString();
            lblPaidInstallmentsPercent.Text = sales.Installments.PaidPercentage.ToPercentageString();

            lblTotalContractsPercent.Text = 100.ToPercentageString();
            lblTotalInstallmentsPercent.Text = 100.ToPercentageString();

            dgvOverdueInstallments.DataSource = sales.TopOverdueInstallments;

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmSalesDashboard_Load(null, null);
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _filter.BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id;
            await SearchSalesAsync(_filter);
        }

        private void dgvTopOverdueInstallments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvOverdueInstallments.Columns.Count != 10)
                throw new Exception();

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.SaleInstallmentId)].Visible = false;

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.SalesContractId)].Visible = false;

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.BuildingName)].HeaderText = "اسم العمارة";

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.ApartmentNumber)].HeaderText = "رقم الشقة";

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.CustomerName)].HeaderText = "اسم العميل";

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.CustomerPhone)].HeaderText = "رقم الهاتف";

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.InstallmentNumber)].HeaderText = "رقم القسط";

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.DueDate)].HeaderText = "تاريخ الاستحقاق";

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.RemainingAmount)].HeaderText = "المبلغ المتبقي";

            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.DaysOverdue)].HeaderText = "أيام التأخير";


            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.BuildingName)].Width = 180;
            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.ApartmentNumber)].Width = 75;
            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.CustomerName)].Width = 140;
            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.CustomerPhone)].Width = 110;
            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.InstallmentNumber)].Width = 85;
            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.DueDate)].Width = 100;
            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.RemainingAmount)].Width = 110;
            dgvOverdueInstallments.Columns[nameof(OverdueInstallmentItemDto.DaysOverdue)].Width = 85;

            dgvOverdueInstallments.AutoSizeColumnsMode =
                 DataGridViewAutoSizeColumnsMode.None;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llReportsCenter_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmReportsCenter frm = new frmReportsCenter();
            frm.ShowDialogIfAdmin();
        }

        private void llSalesContracts_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmSalesContrants frm = new frmSalesContrants();
            frm.ShowDialog();
        }

        private void llInstallmentsContracts_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInstallmentsContracts frm = new frmInstallmentsContracts();
            frm.ShowDialog();
        }

        private void llReciepts_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmReciepts frm = new frmReciepts();
            frm.ShowDialog();
        }
    }
}
