using PresentationLayer.AddLogin;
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

namespace RealEstate.Dashboard
{
    public partial class frmMainDashboard : Form
    {
        private AutoLockManager _autoLockManager;
        private readonly frmLogin _frmLogin;
        public frmMainDashboard(frmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
        }

        private void frmMain_Load(object sender, EventArgs e)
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

        private void UsersToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void CompanyInformationToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void SystemSettingsToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void ReportstoolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ExpensestoolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void OtherExpensesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void CategoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void UnitsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الأرصدةToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الصرفوالحركاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الموردونToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void واتيرالشراءToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void المدفوعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void المرتجعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void المبيعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void updateUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageUsersPermissionsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void العماراتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الأدوارToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الشققToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void التشطيباتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
