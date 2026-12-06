using BusinessLayer.Helpers;
using BusinessLayer.Person;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.People.Enums;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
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

namespace RealEstate.People
{
    public partial class frmPeopleManagement : frmBase
    {
        private bool _isLoading = true;
        private SearchPeopleRequest _searchRequest = new SearchPeopleRequest();
        private enPersonType? _openingFilter=null;
        public frmPeopleManagement(enPersonType? openingFilter=null)
        {
            InitializeComponent();
            _openingFilter = openingFilter;
        }

        private async void frmPeopleManagement_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            SetComboBoxesToDefault();
            _isLoading = false;
            cbPersonType.SelectedIndex = _openingFilter.HasValue ? 
                cbPersonType.FindString(_openingFilter.GetDisplayName()) :cbPersonType.FindString(Messages.AllPersonTypes);
            await SearchPeopleAsync();

        }

        private void SetComboBoxesToDefault()
        {
            cbPersonType.FillComboBox<enPersonType>(Messages.AllPersonTypes);
            cbStatus.FillComboBox<enActivityStatus>(Messages.AllStatuses);
        }

        private async Task SearchPeopleAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var response = await _personService.SearchPeopleAsync(_searchRequest);
            dgvPeople.DataSource = response;
            RefressCount();
            _isLoading = false;
        }

        private void RefressCount()
            => lblCount.Text = dgvPeople.Rows.Count.ToString("N0");


        private void btnAddNewCustomer_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.ShowDialog();
            frmPeopleManagement_Load(sender, e);
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await SearchPeopleAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.IsActive = cbStatus.MapActivityStatus();
            await SearchPeopleAsync();
        }

        private async void cbPersonType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.PersonType = cbPersonType.MapEnumValue<enPersonType>();
            await SearchPeopleAsync();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await SearchPeopleAsync();
        }


        private void dgvPeople_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvPeople.Columns.Count != 8)
                throw new Exception();

            dgvPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvPeople.Columns[nameof(SearchPeopleItemResponse.Address)].HeaderText = Messages.Address;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.FullName)].HeaderText = Messages.FullName;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.IsActive)].HeaderText = Messages.Status;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.AlternatePhone)].HeaderText = Messages.AlternatePhone;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.NationalId)].HeaderText = Messages.NationalId;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.Phone)].HeaderText = Messages.Phone;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.PersonType)].HeaderText = Messages.PersonType;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.PersonId)].HeaderText = Messages.PersonId;

            // Column Widths
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.Address)].Width = 200;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.FullName)].Width = 180;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.IsActive)].Width = 60;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.AlternatePhone)].Width = 95;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.NationalId)].Width = 120;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.Phone)].Width = 95;
            dgvPeople.Columns[nameof(SearchPeopleItemResponse.PersonType)].Width = 100;

        }

        private void cmsModifyUser_Opening(object sender, CancelEventArgs e)
        {
            if (dgvPeople.CurrentRow == null || dgvPeople.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            var cells = dgvPeople.CurrentRow.Cells;
            long personId = (long)cells[nameof(SearchPeopleItemResponse.PersonId)].Value;
            bool isActive = (bool)cells[nameof(SearchPeopleItemResponse.IsActive)].Value;
            changeStatusToolStripMenuItem.Text = isActive ? Messages.Deactivate : Messages.Activate;
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvPeople.CurrentRow.Cells;
            long personId = (long)cells[nameof(SearchPeopleItemResponse.PersonId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeletePersonText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _personService.DeleteByIdAsync(personId);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.Message,
                Messages.FailCaption,
              MessageBoxButtons.OK,
              MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(response.Message,
                    Messages.SuccessCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            await SearchPeopleAsync();
        }

        private void AddToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddNewPerson.PerformClick();
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvPeople.CurrentRow.Cells;
            long personId = (long)cells[nameof(SearchPeopleItemResponse.PersonId)].Value;
            frmAddEditPerson frm = new frmAddEditPerson(personId);
            frm.ShowDialog();
            frmPeopleManagement_Load(sender, e);
        }

        private async void changeStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvPeople.CurrentRow.Cells;
            long personId = (long)cells[nameof(SearchPeopleItemResponse.PersonId)].Value;
            bool isActive = (bool)cells[nameof(SearchPeopleItemResponse.IsActive)].Value;
            if (MessageBox.Show(
                 isActive ? Messages.ConfirmDeactivateUserText : Messages.ConfirmActivateUserText,
                 isActive ? Messages.ConfirmDeactivateCaption : Messages.ConfirmActivateCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _personService.ChangeActivityStatusAsync(personId);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.Message,
                  Messages.FailCaption,
              MessageBoxButtons.OK,
              MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(response.Message,
                    Messages.SuccessCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            await SearchPeopleAsync();
        }

        private void dgvPeople_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvPeople.SetEnumFormatting(e);
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvPeople.CurrentRow.Cells;
            long personId = (long)cells[nameof(SearchPeopleItemResponse.PersonId)].Value;
            frmPersonDetails frm = new frmPersonDetails(personId);
            frm.ShowDialog();
            frmPeopleManagement_Load(sender, e);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvPeople);
        }
    }
}
