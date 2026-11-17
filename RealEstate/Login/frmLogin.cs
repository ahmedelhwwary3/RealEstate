

using BusinessLayer.Users;
using RealEstate.Global.Helpers;
using DataAccessLayer.Repositories.Users.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client.Extensions.Msal;
using RealEstate;
using RealEstate.Dashboard;
using SmartPOS_UILayer.Global;
using BusinessLayer.Authentication;

namespace PresentationLayer.AddLogin
{
    public partial class frmLogin : Form
    { 
        protected readonly IAuthenticationService _authService;
        private (string username, string password) creds;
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
            CredsStorage.GetCredentialsFromRegistry(out creds);
            txtUserName.Text = creds.username.Trim();
            txtPassword.Text = creds.password.Trim();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = (chkShowPassword.Checked == true ? '\0' : '*');
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            var request = new LoginUserRequest
            {
                UserName = txtUserName.Text.Trim(),
                Password = txtPassword.Text.Trim()
            };
           var response= await _authService.LoginAsync(request);
            if (!response.IsSuccess)
            {
                MessageBox.Show( 
                    response.Message,
                    "تسجيل دخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Session.User = response.Session;
            creds.username = txtUserName.Text.Trim();
            creds.password = txtPassword.Text.Trim();
            CredsStorage.SaveCredentialsToRegistry(creds);
            this.Hide();
            frmMainDashboard frm = new frmMainDashboard(this);
            frm.ShowDialog();
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "اسم المستخدم مطلوب");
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
                errorProvider1.SetError(txtPassword, "كلمة السر مطلوبة");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, string.Empty);
            }
        }
    }
}
