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

namespace RealEstate.Reciepts
{
    public partial class frmRentalRecieptsManagement : frmBase
    {
        private long _rentalContractId;
        public frmRentalRecieptsManagement(long rentalContractId)
        {
            InitializeComponent();
            _rentalContractId = rentalContractId;
        }
    }
}
