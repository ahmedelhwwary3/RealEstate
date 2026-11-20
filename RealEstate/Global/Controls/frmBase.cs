using DataAccessLayer.Enums;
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

namespace RealEstate.Global.Controls
{
    public partial class frmBase : Form
    {
        public frmBase()
        {
            InitializeComponent();
        }

        public void ShowDialogIfAdmin( )
        {
            if (Session.User.UserType == enUserType.Employee)
            {
                MessageBox.Show(
                    Messages.NotPermittedText,
                    Messages.NotPermittedCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
              
            this.ShowDialog();
        }
    }
}
