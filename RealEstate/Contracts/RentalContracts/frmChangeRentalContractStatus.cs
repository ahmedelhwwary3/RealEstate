using RealEstate.Global.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static RealEstate.Contracts.RentalContracts.ctrlRentalContractActions;

namespace RealEstate.Contracts.RentalContracts
{
    public partial class frmChangeRentalContractStatus : frmBase
    {
        private long _rentalContractId;
        private enAction _action;
        private long? _buildingId;
        private long? _apartmentId; 
        private long? _personId;
        public frmChangeRentalContractStatus(enAction action, long rentalContractId,long? apartmentId, long? buildingId, long? personId)
        {
            InitializeComponent();
            _rentalContractId = rentalContractId;
            _action = action;
            _buildingId = buildingId;
            _apartmentId = apartmentId;
            _personId = personId;
        }

        private void ctrlRentalContractActions1_OnClose(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmChangeRentalContractStatus_Load(object sender, EventArgs e)
        { 
            ctrlRentalContractActions1.LoadActionData(_action, _rentalContractId,_apartmentId,_buildingId,_personId);
        }
    }
}
