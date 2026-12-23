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

namespace RealEstate.PurchaseInvoices
{
    public partial class frmPurchaseInvoiceDetails : frmBase
    {
        private long _invoiceId;
        public frmPurchaseInvoiceDetails(long invoiceId)
        {
            InitializeComponent();
            _invoiceId = invoiceId;
        }
    }
}
