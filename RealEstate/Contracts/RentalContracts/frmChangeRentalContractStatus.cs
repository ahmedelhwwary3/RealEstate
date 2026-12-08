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
using static RealEstate.Contracts.RentalContracts.ctrlRentalContractActions;

namespace RealEstate.Contracts.RentalContracts
{
    public partial class frmChangeRentalContractStatus : frmBase
    {
        private long _rentalContractId;
        private enAction _action;
        public frmChangeRentalContractStatus(enAction action, long rentalContractId)
        {
            InitializeComponent();
            _rentalContractId = rentalContractId;
            _action = action;
        }

        private async void ctrlRentalContractActions1_OnClose(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void frmChangeRentalContractStatus_Load(object sender, EventArgs e)
        { 
            await ctrlRentalContractActions1.LoadActionData(_action, _rentalContractId);
        }
    }
}
