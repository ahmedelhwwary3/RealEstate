using BusinessLayer.Helpers;
using DataAccessLayer.Repositories.Items.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Inventory
{
    public partial class frmItemDetails : frmBase
    {
        private long _itemId;
        public frmItemDetails(long itemId)
        {
            InitializeComponent();
            _itemId = itemId;
        }

        private void frmItemDetails_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
            var itemDetails = _itemService.GetItemDetails(_itemId);
            if(itemDetails == null)
            {
                MessageBox.Show(
                    Messages.ItemNotFound,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            LoadData(itemDetails);
        }

        private void SetDefaultValues()
        {
            lblNotes.Text = string.Empty;
            lblCategory.Text = Messages.NotAvailable;
            lblIsActive.Text = Messages.NotAvailable;
            lblName.Text = Messages.NotAvailable;
            lblUnit.Text = Messages.NotAvailable;
            lblUnitPriceAVG.Text = Messages.NotAvailable;
            lblUnitPriceMax.Text = Messages.NotAvailable;
            lblUnitPriceMin.Text = Messages.NotAvailable;
            lblIssueCosts.Text = Messages.NotAvailable;
            lblIssueQuantities.Text = Messages.NotAvailable;
            lblPurchaseCosts.Text = Messages.NotAvailable;
            lblPurchaseQuantities.Text = Messages.NotAvailable;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadData(GetItemDetailsResponse details)
        {
            lblNotes.Text = details.Notes;
            lblCategory.Text = details.ItemDetailsCategory.GetDisplayName();
            lblIsActive.Text = details.IsActive ? Messages.Active : Messages.Inactive;
            lblName.Text = details.ItemName;
            lblUnit.Text = details.UnitDetails.Type.GetDisplayName();
            lblUnitPriceAVG.Text = details.UnitDetails.CostAVG.ToString("N2");
            lblUnitPriceMax.Text = details.UnitDetails.CostMax.ToString("N2");
            lblUnitPriceMin.Text = details.UnitDetails.CostMin.ToString("N2");
            lblIssueCosts.Text = details.IssueCosts.ToString("N0");
            lblIssueQuantities.Text = details.IssueQuantities.ToString("N2");
            lblPurchaseCosts.Text = details.PurchaseCosts.ToString("N0");
            lblPurchaseQuantities.Text = details.PurchaseQuantities.ToString("N2");
        }
    }
}
