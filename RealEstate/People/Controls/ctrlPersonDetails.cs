using DataAccessLayer.Repositories.People.DTOs;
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

namespace RealEstate.People.Controls
{
    public partial class ctrlPersonDetails : UserControl
    {
        private GetPersonByIdResponse? _person;
        public ctrlPersonDetails()
        {
            InitializeComponent();
        }

        public void SetDefaultValues()
        {
            lblAddress.Text = Messages.NotAvailable;
            lblAlternatePhone.Text = Messages.NotAvailable;
            lblFullName.Text = Messages.NotAvailable;
            lblIsActive.Text = Messages.NotAvailable;
            lblNationalId.Text = Messages.NotAvailable;
            lblPhone.Text = Messages.NotAvailable;
            lblNotes.Text = Messages.NotAvailable;
        }

        public void LoadData(GetPersonByIdResponse? person)
        {
            if (person == null)
            {
                MessageBox.Show(Messages.PersonNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                this.Enabled = false;
                return;
            }

            this.Enabled = true;
            lblFullName.Text = person.FullName;
            lblPhone.Text = person.Phone;
            lblAlternatePhone.Text = person.AlternatePhone;
            lblNationalId.Text = person.NationalId;
            lblAddress.Text = person.Address;
            lblNotes.Text = person.Notes;
            lblIsActive.Text = person.IsActive ? Messages.Active : Messages.Inactive;
        }

        private void llEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(_person.PersonId);
            frm.ShowDialog();
            LoadData(_person);
        }
    }
}
