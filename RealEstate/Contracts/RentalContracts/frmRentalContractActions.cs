using RealEstate.Global.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Contracts.RentalContracts
{
    public partial class frmRentalContractActions : frmBase
    {
        public frmRentalContractActions()
        {
            InitializeComponent();
        }

        private void ctrlRentalContractActions1_OnClose(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
