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

namespace RealEstate.People
{
    public partial class frmAddEditPerson : frmBase
    {
        private enFormMode _mode;
        private long _personId;
        public frmAddEditPerson()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        public frmAddEditPerson(long personId)
        {
            InitializeComponent();
            _personId = personId;
            _mode = enFormMode.Edit;
        }

        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {

        }
    }
}
