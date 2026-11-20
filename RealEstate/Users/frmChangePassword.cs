using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using DataAccessLayer.Repositories.User.DTOs;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer.Users;

namespace RealEstate.Users
{
    public partial class frmChangePassword : frmBase
    {
        private long _userId;
        protected readonly IUserService _userService;
        public frmChangePassword(long userId)
        {
            InitializeComponent();
            _userId = userId;
            _userService = Program.ServiceProvider.GetRequiredService<IUserService>();
            if (_userService == null)
                return;
        }

        public frmChangePassword( )
        {
            InitializeComponent();
            _userId = Session.User.UserId;
            _userService = Program.ServiceProvider.GetRequiredService<IUserService>();
            if (_userService == null)
                return;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            var request = new ChangeUserPasswordRequest
            {
                LoggedUserId=Session.User.UserId,
                ConfirmPassword=txtConfirmPassword.Text,
                CurrentPassword=txtCurrentPassword.Text,
                NewPassword=txtPassword.Text,
                UserId=_userId
            };
            var response = await _userService.ChangePasswordAsync(request);
            if (!response.IsSuccess)
            {
                MessageBox.Show(
                    response.Message,
                      Messages.FailCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                  response.Message,
                     Messages.SuccessCaption,
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Information); 

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void frmChangePassword_Load(object sender, EventArgs e)
        {
            string? userName = await _userService.GetUserNameByIdAsync(_userId);
            if (string.IsNullOrEmpty(userName))
            {
                if (MessageBox.Show(
                   "هذا المستخدم غير موجود",
                  Messages.NotFoundCaption,
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error) == DialogResult.OK)
                    this.Close();
            }

            txtUserName.Text = userName;
            bool isLoggedEmployee = Session.User.UserType == DataAccessLayer.Enums.enUserType.Employee;
            txtCurrentPassword.Enabled = isLoggedEmployee;
            txtConfirmPassword.Clear();
            txtCurrentPassword.Clear();
            txtPassword.Clear();
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, string.Empty);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCurrentPassword, Messages.RequiredField );
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {  
            if (!Regex.IsMatch(txtPassword.Text, @"^.{6,}$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, string.Empty);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "كلمة السر يجب أن تكون على الأقل 6 أحرف");
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = false;
                return;
            }

            if (string.Equals(txtPassword.Text, txtConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "كلمتا السر غير متطابقتان");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, string.Empty);
            }
        }
    }
}
