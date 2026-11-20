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

        
    }
}
