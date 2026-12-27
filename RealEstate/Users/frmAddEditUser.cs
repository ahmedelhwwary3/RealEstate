using DataAccessLayer.Enums;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using DataAccessLayer.Repositories.User.DTOs;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BusinessLayer.Users;
using DataAccessLayer.Helpers;
using DataAccessLayer.Repositories.Users.Enums;

namespace RealEstate.Users
{
    public partial class frmAddEditUser : frmBase
    {
        private bool _isLoggedUser;
        private long? _userId=null;
        private enFormMode _mode;
        public frmAddEditUser()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        public frmAddEditUser(long userId)
        {
            InitializeComponent();
            _userId = userId;
            _mode = enFormMode.Edit;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_mode == enFormMode.Edit)
            {
                var editRequest = new UpdateUserRequest
                {
                    UserId = _userId.Value,
                    IsActive = chkIsActive.Checked,
                    FullName = txtFullName.Text.Trim(),
                    UserType = rbEmployee.Checked ? enUserType.Employee : enUserType.Admin,
                    UserName=txtUserName.Text.Trim()
                };
                var editResponse = _userService.Update(editRequest);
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
                frmAddEditUser_Load(null, null);
                return;
            }


            var addRequest = new AddUserRequest
            {
                IsActive = chkIsActive.Checked,
                Password = txtPassword.Text.Trim(),
                ConfirmPassword = txtConfirmPassword?.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                UserType = rbEmployee.Checked ? enUserType.Employee : enUserType.Admin,
                CreatedByUserId = Session.User.UserId,
                UserName = txtUserName.Text.Trim()
            };
            var response = _userService.Add(addRequest);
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
            _mode = enFormMode.Edit;
            _userId = response.Id;
            frmAddEditUser_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            SetDefaultData();
            if (_mode == enFormMode.Edit)
            {
                LoadData();
            }
        }

        private void SetDefaultData()
        {
            _isLoggedUser = Session.User.UserId == _userId; 
            txtPassword.Visible = _mode == enFormMode.Add;
            txtConfirmPassword.Visible = _mode == enFormMode.Add;
            SetTitle();
            txtPassword.Clear();
            txtFullName.Clear();
            txtConfirmPassword.Clear();
            txtUserName.Clear();
            rbEmployee.Checked = true;
            chkIsActive.Checked = true;
            if (_isLoggedUser)
            {
                rbAdmin.Enabled = false;
                rbEmployee.Enabled = false;
                chkIsActive.Enabled = false;
            }
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ?
                Messages.AddUser : Messages.UpdateUser;
        }
        private void LoadData()
        {
            var user = _userService.GetById(_userId.Value);
            if (user == null)
            {
                MessageBox.Show(Messages.UserNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }
            txtFullName.Text = user.FullName;
            txtUserName.Text = user.UserName;
            chkIsActive.Checked = user.IsActive;
            rbEmployee.Checked = user.UserType == enUserType.Employee;
            rbAdmin.Checked = user.UserType == enUserType.Admin;
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (!Regex.IsMatch(txtPassword.Text, Global.Helpers.GlobalFormats.Password))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, Messages.PasswordPattern);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, string.Empty);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        { 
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

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if ( string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, Messages.RequiredField);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, string.Empty);
            }

            var uniqueResult = _userService.IsUserNameUnique(txtUserName.Text.Trim(), _userId);
            if (!uniqueResult.IsSuccess)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, uniqueResult.Message);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, string.Empty);
            }
        }
    }
}
