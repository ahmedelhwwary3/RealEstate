
using Azure.Core;
using BusinessLayer.Users;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate;
using RealEstate.Global.Controls;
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
        private SearchUsersRequest _searchRequest;

        public frmUsersManagement()
        {
            InitializeComponent();
            _userService = Program.ServiceProvider.GetRequiredService<IUserService>();
            if (_userService == null)
                return;
        }


        private async void frmUsersManagement_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            SetComboBoxesToDefault();
            await SearchUsersAsync();
            _isLoading = false;
        }

        private async Task SearchUsersAsync()
        {
            var response = await _userService.SearchUsersAsync(_searchRequest);
            dgvUsers.DataSource = response;
            RefressCount();
        }

        private async void cbUserType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _searchRequest.UserType = GetUserTypeFilter();
            await SearchUsersAsync();
        }

        private async void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _searchRequest.Status = GetUserStatusFilter();
            await SearchUsersAsync();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await SearchUsersAsync();
        }

        private void SetComboBoxesToDefault()
        {
            cbUserType.Items.Clear();
            cbUserType.Items.AddRange(new string[3] { "الكل", "المدير", "الموظف" });
            cbUserType.SelectedIndex = 0;

            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new string[3] { "الكل", "النشط", "غير النشط" });
            cbStatus.SelectedIndex = 0;

            _searchRequest = new SearchUsersRequest()
            {
                SearchText = string.Empty,
                Status = enRecordStatusFilter.All,
                UserType = enUserTypeFilter.All
            };
        }

        private void RefressCount()
            => lblCount.Text = dgvUsers.Rows.Count.ToString("N0");

        private enUserTypeFilter GetUserTypeFilter()
        {
            return cbUserType.SelectedIndex switch
            {
                0 => enUserTypeFilter.All,
                1 => enUserTypeFilter.Administrator,
                _ => enUserTypeFilter.Employee,
            };
        }

        private enRecordStatusFilter GetUserStatusFilter()
        {
            return cbStatus.SelectedIndex switch
            {
                0 => enRecordStatusFilter.All,
                1 => enRecordStatusFilter.Active,
                _ => enRecordStatusFilter.Inactive
            };
        }

        private async void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            var cells = dgvUsers.CurrentRow.Cells;
            long userId = (long)cells[nameof(SearchUsersResponse.UserId)].Value;
            bool isActive = (bool)cells[nameof(SearchUsersResponse.IsActive)].Value;
            bool isLoggedAdmin = Session.User.UserId == userId;
            ActivateOrDeactivateToolStripMenuItem.Enabled = !isLoggedAdmin;
            DeleteUserToolStripMenuItem.Enabled = !isLoggedAdmin;
            ActivateOrDeactivateToolStripMenuItem.Text = isActive ? Messages.Deactivate :Messages.Activate ;  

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

            dgvUsers.Columns[nameof(SearchUsersResponse.UserId)].Visible = false;

            dgvUsers.Columns[nameof(SearchUsersResponse.CreatedDate)].HeaderText = "تاريخ الإنشاء";
            dgvUsers.Columns[nameof(SearchUsersResponse.FullName)].HeaderText = "الاسم بالكامل";
            dgvUsers.Columns[nameof(SearchUsersResponse.IsActive)].HeaderText = "الحالة";
            dgvUsers.Columns[nameof(SearchUsersResponse.UserType)].HeaderText = "نوعية المستخدم";
            dgvUsers.Columns[nameof(SearchUsersResponse.Username)].HeaderText = "اسم الحساب";

            // Column Widths
            dgvUsers.Columns[nameof(SearchUsersResponse.CreatedDate)].Width = 120;
            dgvUsers.Columns[nameof(SearchUsersResponse.FullName)].Width = 200;
            dgvUsers.Columns[nameof(SearchUsersResponse.IsActive)].Width = 80;
            dgvUsers.Columns[nameof(SearchUsersResponse.UserType)].Width = 120;
            dgvUsers.Columns[nameof(SearchUsersResponse.Username)].Width = 130;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialogIfAdmin();
            frmUsersManagement_Load(null, null);
        }

        private void AddUserToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            btnAddUser_Click(sender, e);
        }

        private void EditUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long userId = (long)dgvUsers.CurrentRow.Cells[nameof(SearchUsersResponse.UserId)].Value;

            var frm = new frmAddEditUser(userId);
            frm.ShowDialogIfAdmin();
            frmUsersManagement_Load(null, null);
        }

        private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long userId = (long)dgvUsers.CurrentRow.Cells[nameof(SearchUsersResponse.UserId)].Value;

            var frm = new frmChangePassword(userId);
            frm.ShowDialogIfAdmin();
            frmUsersManagement_Load(null, null);
        }

        private async void DeleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long userId = (long)dgvUsers.CurrentRow.Cells[nameof(SearchUsersResponse.UserId)].Value;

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

        private async void ActivateOrDeactivateUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long userId = (long)dgvUsers.CurrentRow.Cells[nameof(SearchUsersResponse.UserId)].Value;
            var cells = dgvUsers.CurrentRow.Cells;
            bool isActive = (bool)cells[nameof(SearchUsersResponse.IsActive)].Value;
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmUsersManagement_Load(null, null);
        }

        private void AddUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddNewUser.PerformClick();
        }
    }
}
