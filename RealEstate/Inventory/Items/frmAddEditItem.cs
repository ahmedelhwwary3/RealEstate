using BusinessLayer.Helpers;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Items.Enums;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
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

namespace RealEstate.Inventory
{
    public partial class frmAddEditItem : frmBase
    {
        private enFormMode _mode;
        private long? _itemId = null;
        public frmAddEditItem(long itemId)
        {
            InitializeComponent();
            _itemId = itemId;
            _mode = enFormMode.Edit;
        }

        public frmAddEditItem()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        private void frmAddEditItem_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
            if (_mode == enFormMode.Edit)
            {
                LoadData();
            }
        }

        private void SetDefaultValues()
        {
            lblTitle.Text = _mode == enFormMode.Add ? Messages.AddItem : Messages.EditItem;

            cbCategories.FillComboBox<enItemCategory>();
            cbCategories.SelectedIndex = 0;
            cbUnits.FillComboBox<enItemUnit>();
            cbUnits.SelectedIndex = 0;

            txtItemName.Clear();
            txtNotes.Clear();
            chkIsActive.Checked = true;
        }

        private void LoadData()
        {
            var item = _itemService.GetItemById(_itemId.Value);
            txtItemName.Text = item.ItemName;
            txtNotes.Text = item.Notes;

            cbCategories.SelectedIndex = cbCategories.FindString(item.Category.GetDisplayName());
            cbUnits.SelectedIndex = cbUnits.FindString(item.Unit.GetDisplayName());

            chkIsActive.Checked = item.IsActive;
        }

        private void txtItemName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtItemName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtItemName, Messages.RequiredField);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtItemName, string.Empty);
            }

            var uniqueResult = _itemService.IsUniqueName(txtItemName.Text.Trim(),_itemId);
            if (!uniqueResult.IsSuccess)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtItemName, uniqueResult.Message);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtItemName, string.Empty);
            }
        }
         

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            if (_mode == enFormMode.Add)
            {
                var addRequest = new AddItemRequest
                {
                    IsActive = chkIsActive.Checked,
                    ItemName = txtItemName.Text.Trim(),
                    Notes = txtNotes.Text.Trim(),
                    Category = cbCategories.MapEnumValue<enItemCategory>().Value,
                    Unit = cbUnits.MapEnumValue<enItemUnit>().Value,
                    UserId = Session.User.UserId
                };
                var addResponse = _itemService.Add(addRequest);
                if (!addResponse.IsSuccess)
                {
                    MessageBox.Show(addResponse.Message,
                    Messages.FailCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(addResponse.Message,
                Messages.SuccessCaption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                _itemId = addResponse.Id;
                _mode = enFormMode.Edit;
                frmAddEditItem_Load(null, null);
                return;
            }

            var editRequest = new UpdateItemRequest
            {
                ItemId = _itemId.Value,
                IsActive = chkIsActive.Checked,
                ItemName = txtItemName.Text.Trim(),
                Notes = txtNotes.Text.Trim(),
                Unit = cbUnits.MapEnumValue<enItemUnit>().Value,
                Category = cbCategories.MapEnumValue<enItemCategory>().Value,
                UserId = Session.User.UserId
            };
            var editResponse = _itemService.Update(editRequest);
            if (!editResponse.IsSuccess)
            {
                MessageBox.Show(editResponse.Message,
            Messages.FailCaption,
              MessageBoxButtons.OK,
              MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(editResponse.Message,
              Messages.SuccessCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            frmAddEditItem_Load(null, null);
            return;
        }
    }
}
