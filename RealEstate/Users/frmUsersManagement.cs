
using Azure.Core;
using BusinessLayer.Users;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.Users; 
using SmartPOS_UILayer.Global;
using System.ComponentModel;
using System.Data;

namespace PresentationLayer.Users
{
    public partial class frmUsersManagement : frmBase
    {
        private bool _isLoading = true;
        protected readonly IUserService _userService;
        private SearchUsersRequest _searchRequest=new SearchUsersRequest();

        public frmUsersManagement()
        {
            InitializeComponent();
            _userService = Program.ServiceProvider.GetRequiredService<IUserService>();
            if (_userService == null)
                return;
        }


        private async void frmUsersManagement_Load(object sender, EventArgs e)
        { 
            SetComboBoxesToDefault(); 
            await SearchUsersAsync();
         
        }

        private async Task SearchUsersAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var response = await _userService.SearchUsersAsync(_searchRequest);
            dgvUsers.DataSource = response;
            RefressCount();
            _isLoading = false;
        }

        private async void cbUserType_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _searchRequest.UserType = cbUserType.MapUserType();
            await SearchUsersAsync(); 
        }

        private async void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _searchRequest.IsActive = cbStatus.MapActivityStatus();
            await SearchUsersAsync(); 
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        { 
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await SearchUsersAsync(); 
        }

        private void SetComboBoxesToDefault()
        {
            _isLoading = true;
            cbUserType.FillWithUserTypes(Messages.AllUserTypes);
            cbStatus.FillWithActivityStatuses(Messages.AllStatuses);
            _isLoading = false;
        }

        private void RefressCount()
            => lblCount.Text = dgvUsers.Rows.Count.ToString("N0");
         
         

        private async void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            var cells = dgvUsers.CurrentRow.Cells;
            long userId = (long)cells[nameof(SearchUsersItemResponse.UserId)].Value;
            bool isActive = (bool)cells[nameof(SearchUsersItemResponse.IsActive)].Value;
            bool isLoggedAdmin = Session.User.UserId == userId;
            changeStatusToolStripMenuItem.Enabled = !isLoggedAdmin;
            deleteToolStripMenuItem.Enabled = !isLoggedAdmin;
            changeStatusToolStripMenuItem.Text = isActive ? Messages.Deactivate :Messages.Activate ;  

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvUsers.Columns.Count != 6)
                throw new Exception();

            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvUsers.Columns[nameof(SearchUsersItemResponse.UserId)].Visible = false;

            dgvUsers.Columns[nameof(SearchUsersItemResponse.CreatedDate)].HeaderText = Messages.CreatedDate;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.FullName)].HeaderText = Messages.FullName;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.IsActive)].HeaderText = Messages.Status;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.UserType)].HeaderText = Messages.UserType;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.Username)].HeaderText = Messages.Username;

            // Column Widths
            dgvUsers.Columns[nameof(SearchUsersItemResponse.CreatedDate)].Width = 120;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.FullName)].Width = 200;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.IsActive)].Width = 80;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.UserType)].Width = 120;
            dgvUsers.Columns[nameof(SearchUsersItemResponse.Username)].Width = 130;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialogIfAdmin();
            frmUsersManagement_Load(sender, e);
        }

        private void AddUserToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            btnAddUser_Click(sender, e);
        }

        private void EditUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long userId = (long)dgvUsers.CurrentRow.Cells[nameof(SearchUsersItemResponse.UserId)].Value;

            var frm = new frmAddEditUser(userId);
            frm.ShowDialogIfAdmin();
            frmUsersManagement_Load(sender, e);
        }

        private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long userId = (long)dgvUsers.CurrentRow.Cells[nameof(SearchUsersItemResponse.UserId)].Value;

            var frm = new frmChangePassword(userId);
            frm.ShowDialogIfAdmin();
            frmUsersManagement_Load(sender, e);
        }

        private async void DeleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvUsers.CurrentRow.Cells;
            long userId = (long)cells[nameof(SearchUsersItemResponse.UserId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteUserText, 
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _userService.DeleteIfNotLoggedAdminAsync(userId, Session.User.UserId);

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
            await SearchUsersAsync();

        }

        private async void ChangeUserStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvUsers.CurrentRow.Cells;
            long userId = (long)cells[nameof(SearchUsersItemResponse.UserId)].Value; 
            bool isActive = (bool)cells[nameof(SearchUsersItemResponse.IsActive)].Value;
            if (MessageBox.Show(
                 isActive? Messages.ConfirmDeactivateUserText : Messages.ConfirmActivateUserText,  
                 isActive ? Messages.ConfirmDeactivateCaption : Messages.ConfirmActivateCaption,  
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _userService.ChangeActivityStatusAsync(userId);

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

            await SearchUsersAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await SearchUsersAsync();
        }

        private void AddUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddNewUser.PerformClick();
        }
    }
}
