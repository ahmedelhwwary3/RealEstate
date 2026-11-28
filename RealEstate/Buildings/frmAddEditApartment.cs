using BusinessLayer.Apartment;
using DataAccessLayer.Enums;
using Microsoft.Extensions.DependencyInjection;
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

namespace RealEstate.Buildings
{
    public partial class frmAddEditApartment : frmBase
    {
        private enFormMode _mode;
        private readonly IApartmentService _apartmentService;
        private long _apartmentId;
        public frmAddEditApartment()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
            _apartmentService = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            if (_apartmentService == null)
                return;
        }

        public frmAddEditApartment(long apartmentId)
        {
            InitializeComponent();
            _mode = enFormMode.Edit;
            _apartmentId = apartmentId;
            _apartmentService = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            if (_apartmentService == null)
                return;
        }
    }
}
