using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using DataAccessLayer.Enums;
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
using SmartPOS_UILayer.Global.Helpers;

namespace RealEstate.Users
{
    public partial class frmChangePassword : frmBase
    {
        private bool _isLoggedEmployee = Session.User.UserType == enUserType.Employee;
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

        public frmChangePassword()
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
                   Messages.UserNotFoundText,
                   Messages.NotFoundCaption,
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error) == DialogResult.OK)
                    this.Close();
            }

            txtUserName.Text = userName; 
            txtCurrentPassword.Enabled = _isLoggedEmployee;
            txtConfirmPassword.Clear();
            txtCurrentPassword.Clear();
            txtPassword.Clear();
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCurrentPassword.Text) && _isLoggedEmployee)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, Messages.RequiredField);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCurrentPassword, string.Empty );
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {  
            if (Regex.IsMatch(txtPassword.Text, GlobalFormats.Password))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, Messages.PasswordPattern);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = false;
                return;
            }

            if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, Messages.PasswordsNotMatching);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, string.Empty);
            }
        }
    }
}
