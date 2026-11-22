using PresentationLayer.AddLogin;
using PresentationLayer.Users;
using RealEstate.Global.Helpers;
using RealEstate.Settings;
using RealEstate.Users;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using DataAccessLayer.Enums;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Dashboard
{
    public partial class frmMain : Form
    {
        private AutoLockManager _autoLockManager;
        private readonly frmLogin _frmLogin;
        public frmMain(frmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            SetAutoLockTimer();
            HandleFormsAccessibility();
        }

        private void HandleFormsAccessibility()
        {
            if (Session.User.UserType == enUserType.Employee)
            {
                usersToolStripMenuItem1.Enabled = false;
                settingsToolStripMenuItem1.Enabled = false;
            }
        }

        private void SetAutoLockTimer()
        {
            if (Session.User.AutoLockSetting.HasValue)
            {
                _autoLockManager = new AutoLockManager(
                 autoLockTime: Session.User.AutoLockSetting.Value,
                  () => LogoutToolStripMenuItem_Click(null, null));
                _autoLockManager.Start();
            }
        }

        private void LogoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _frmLogin.Show();
            this.Close();
        }

        private void usersToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmUsersManagement frm = new frmUsersManagement();
            frm.ShowDialogIfAdmin();
        }

        private void settingsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddEditSettings frm = new frmAddEditSettings();
            frm.ShowDialogIfAdmin();
        }

        private void changePasswordoolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
        }

        private void exitAppoolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowExitMessage();
        }

        private void ShowExitMessage()
        {
            if (MessageBox.Show(
                 Messages.ConfirmExitAppText,
                 Messages.ConfirmExitAppCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            Application.Exit();
        }

        private void salesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSalesDashboard frm = new frmSalesDashboard();
            frm.ShowDialog();
        }
    }
}
