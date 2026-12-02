using DataAccessLayer.Enums;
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

namespace RealEstate.Contracts
{
    public partial class frmAddEditSaleContract : frmBase
    {
        private enFormMode _mode;
        private long _saleContractId;
        public frmAddEditSaleContract()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        public frmAddEditSaleContract(long saleContractId)  
        {
            InitializeComponent();
            _saleContractId = saleContractId;
            _mode = enFormMode.Edit;
        }
    }
}
