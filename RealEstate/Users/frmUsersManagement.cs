
using Azure.Core;
using BusinessLayer.Users;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.Users.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using RealEstate.Users;
using RepositoryLayer.Enums;
using SmartPOS_UILayer.Global;
using System.ComponentModel;
using System.Data;

namespace PresentationLayer.Users
{
    public partial class frmUsersManagement : frmBase
    {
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
            SetComboBoxesToDefault();
            var request = new SearchUsersRequest
            {
                Status = enRecordStatusFilter.All,
                UserType = enUserTypeFIlter.All
            };
            await SearchUsersAsync();
        }

        private async Task SearchUsersAsync()
        {
            var response = await _userService.SearchUsersAsync(_searchRequest);
            dgvUsers.DataSource = response;
            RefressCount();
        }

        private async void cbUserType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.UserType = GetUserTypeFilter();
            await SearchUsersAsync();
        }

        private async void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.Status = GetUserStatusFilter();
            await SearchUsersAsync();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await SearchUsersAsync();
        }

        private void SetComboBoxesToDefault()
        {
            cbUserType.Items.Clear();
            cbUserType.Items.AddRange(new string[3] { "الكل", "المدير", "الموظف" });
            cbUserType.SelectedIndex = 0;

            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new string[4] { "الكل", "النشط", "غير النشط", "المحذوف" });
            cbStatus.SelectedIndex = 0;
        }

        private void RefressCount()
            => lblCount.Text = dgvUsers.Rows.Count.ToString();

        private enUserTypeFIlter GetUserTypeFilter()
        {
            return cbUserType.Text switch
            {
                "الكل" => enUserTypeFIlter.All,
                "المدير" => enUserTypeFIlter.Administrator,
                _ => enUserTypeFIlter.Employee,
            };
        }

        private enRecordStatusFilter GetUserStatusFilter()
        {
            return cbUserType.Text switch
            {
                "الكل" => enRecordStatusFilter.All,
                "النشط" => enRecordStatusFilter.Active,
                "غير النشط" => enRecordStatusFilter.Inactive,
                _ => enRecordStatusFilter.Deleted,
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
            var status = (enRecordStatus)cells[nameof(SearchUsersResponse.Status)].Value; 
            bool isLoggedAdmin = Session.User.UserId == userId;
            bool isTheOnlySystemAdmin = await _userService.IsTheOnlySystemAdminAsync(userId);
            ActivateOrDeactivateToolStripMenuItem.Enabled = !isLoggedAdmin && !isTheOnlySystemAdmin;
            DeleteUserToolStripMenuItem.Enabled = !isLoggedAdmin && !isTheOnlySystemAdmin && status!=enRecordStatus.Deleted;
            ActivateOrDeactivateToolStripMenuItem.Text = status==enRecordStatus.Active ? "تعطيل" : "تنشيط";

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvUsers.Columns.Count != 7)
                throw new Exception();

            dgvUsers.Columns[nameof(SearchUsersResponse.UserId)].Visible = false;

            dgvUsers.Columns[nameof(SearchUsersResponse.CreatedDate)].HeaderText = "تاريخ الانشاء";

            dgvUsers.Columns[nameof(SearchUsersResponse.FullName)].HeaderText = "الاسم بالكامل";

            dgvUsers.Columns[nameof(SearchUsersResponse.LastLogin)].HeaderText = "آخر تسجيل دخول";

            dgvUsers.Columns[nameof(SearchUsersResponse.Status)].HeaderText = "الحالة";

            dgvUsers.Columns[nameof(SearchUsersResponse.UserType)].HeaderText = "نوعية المستخدم";

            dgvUsers.Columns[nameof(SearchUsersResponse.Username)].HeaderText = "اسم الحساب";

            dgvUsers.Columns[nameof(SearchUsersResponse.CreatedDate)].FillWeight = 30;
            dgvUsers.Columns[nameof(SearchUsersResponse.FullName)].FillWeight = 50;
            dgvUsers.Columns[nameof(SearchUsersResponse.LastLogin)].FillWeight = 30;
            dgvUsers.Columns[nameof(SearchUsersResponse.Status)].FillWeight = 20;
            dgvUsers.Columns[nameof(SearchUsersResponse.UserType)].FillWeight = 20;
            dgvUsers.Columns[nameof(SearchUsersResponse.Username)].FillWeight = 30;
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
                 "هل أنت متأكد من حذف هذا المستخدم من النظام؟",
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
    }
}
