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
    public partial class frmSalesRecieptsManagement : frmBase
    {
        private long _saleContractId; 
        public frmSalesRecieptsManagement(long saleContractId )
        {
            InitializeComponent();
            _saleContractId = saleContractId; 
        }

        public frmSalesRecieptsManagement( )
        {
            InitializeComponent();
        }
    }
}
