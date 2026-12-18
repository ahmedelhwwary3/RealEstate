using DataAccessLayer.Enums;
using RealEstate.Global.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.PurchaseInvoices
{
    public partial class frmAddPurchaseInvoice : frmBase
    {
        private long _personId;
        private frmEditPurchaseInvoiceItems _frmEditItems;
        private enum enTabIndex
        {
            Person = 0, Invoice = 1
        }
        private enFormMode _mode;
        public frmAddPurchaseInvoice()
        {
            InitializeComponent();
        }

        private void ctrlSearchPerson1_OnPersonFound(object sender, RealEstate.People.Controls.ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            tpInvoice.Enabled = true;
            this.AcceptButton = btnNext;
            _personId = e.PersonId;
            btnSave.Enabled = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Invoice;
            this.AcceptButton = btnSave;
        }

        private void frmAddEditPurchaseInvoice_Load(object sender, EventArgs e)
        {
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            tpInvoice.Enabled = false;
            this.AcceptButton = ctrlSearchPerson1.SearchButton;
            SetDefaultContractValues();
            if (_mode == enFormMode.Edit)
            {
                ctrlSearchPerson1.LoadData(_personId);
                LoadContractData();
            }
        }

        private void SetDefaultContractValues()
        {
         
        }

        private void LoadContractData()
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (_frmEditItems == null || _frmEditItems.IsDisposed)
            {
                _frmEditItems = new frmEditPurchaseInvoiceItems();
                _frmEditItems.OnItemsSelected += RefreshInvoiceItems;
            }

            if (!_frmEditItems.Visible)
            {
                _frmEditItems.ShowDialog(this);
            }
        }

        private void RefreshInvoiceItems(object sender,frmEditPurchaseInvoiceItems.ItemSelectedEventArgs e)
        {
            dgvInvoiceItems.DataSource = e.SelectedItems;
            lblCount.Text= dgvInvoiceItems.Rows.Count.ToString("N0");
        }
    }
}
