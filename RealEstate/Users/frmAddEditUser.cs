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

namespace RealEstate.Users
{
    public partial class frmAddEditUser : frmBase
    {
        private long? _userId;
        public frmAddEditUser(long? userId=null)
        {
            InitializeComponent();
            _userId = userId;
        }
    }
}
