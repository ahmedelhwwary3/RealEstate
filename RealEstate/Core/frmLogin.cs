

using BusinessLayer.Authentication;
using DataAccessLayer.Repositories.User.DTOs; 
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client.Extensions.Msal;
using RealEstate;
using RealEstate.Core;
using RealEstate.Dashboards;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;

namespace PresentationLayer.Core
{
    public partial class frmLogin : Form
    { 
        protected readonly IAuthenticationService _authService;
        private (string username, string password) _creds;
        private bool _rememberMe;
        public frmLogin()
        { 
            InitializeComponent();
            _authService = Program.ServiceProvider.GetRequiredService<IAuthenticationService>();
            if (_authService == null)
                return;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            CredsStorage.GetRememberMeFromRegistry(out _rememberMe);
            CredsStorage.GetCredentialsFromRegistry(out _creds);
            chkRemember.Checked = _rememberMe;
            if (_rememberMe)
            {
                txtUserName.Text = _creds.username.Trim();
                txtPassword.Text = _creds.password.Trim();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = (chkShowPassword.Checked == true ? '\0' : '*');
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            var request = new LoginUserRequest
            {
                UserName = txtUserName.Text.Trim(),
                Password = txtPassword.Text.Trim()
            };
            var response = _authService.Login(request);
            if (!response.IsSuccess)
            {
                MessageBox.Show(
                    response.Message,
                    Messages.Login,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                CredsStorage.RemoveCredentialsFromRegistry();
                return;
            }

            Session.User = response.Session;
            _creds.username = txtUserName.Text.Trim();
            _creds.password = txtPassword.Text.Trim();
            _rememberMe = chkRemember.Checked;
            CredsStorage.SaveCredentialsToRegistry(_creds);
            CredsStorage.SaveRememberMeToRegistry(_rememberMe);
            if (!_rememberMe)
            {
                txtPassword.Clear();
                txtUserName.Clear();
            }
            this.Hide();
            frmMain frm = new frmMain(this);
            frm.ShowDialog();
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, Messages.RequiredField);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, string.Empty);
            }
        }

        private void txtPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, Messages.RequiredField);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, string.Empty);
            }
        }
    }
}
