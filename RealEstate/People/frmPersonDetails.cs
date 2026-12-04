using BusinessLayer.Person;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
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
    public partial class frmPersonDetails : frmBase
    {
        private long _personId; 
        public frmPersonDetails(long personId)
        {
            InitializeComponent();
            _personId = personId; 
     
        }

        private async void frmPersonDetails_Load(object sender, EventArgs e)
        { 
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            var person = await _personService.GetByIdAsync(_personId); 
            ctrlPersonDetails.LoadData(person);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         
    }
}
