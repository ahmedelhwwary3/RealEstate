using BusinessLayer.Helpers;
using BusinessLayer.Person;
using DataAccessLayer.Repositories.People.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.People.Controls
{
    public partial class ctrlPersonDetails : UserControl
    {
        private GetPersonByIdResponse? _person;
        protected IPersonService _personService;
        public ctrlPersonDetails()
        {
            InitializeComponent();
            if (Program.ServiceProvider == null)
                return;

            _personService = Program.ServiceProvider.GetRequiredService<IPersonService>();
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
            lblPersonId.Text = Messages.NotAvailable;
            llEditPerson.Enabled = false;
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
            lblPersonId.Text = person.PersonId.ToString("N0");
            lblFullName.Text = person.FullName;
            lblPhone.Text = person.Phone;
            lblAlternatePhone.Text = person.AlternatePhone;
            lblNationalId.Text = person.NationalId;
            lblAddress.Text = person.Address;
            lblNotes.Text = person.Notes;
            lblType.Text = person.PersonType.GetDisplayName();
            lblIsActive.Text = person.IsActive ? Messages.Active : Messages.Inactive;
            _person = person;
            llEditPerson.Enabled = true;
        }

        public void LoadData(long personId)
        {
            var person = _personService.GetById(personId);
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
            lblType.Text = person.PersonType.GetDisplayName();
            lblPersonId.Text = person.PersonId.ToString("N0");
            lblFullName.Text = person.FullName;
            lblPhone.Text = person.Phone;
            lblAlternatePhone.Text = person.AlternatePhone;
            lblNationalId.Text = person.NationalId;
            lblAddress.Text = person.Address;
            lblNotes.Text = person.Notes;
            lblIsActive.Text = person.IsActive ? Messages.Active : Messages.Inactive;
            _person = person;
            llEditPerson.Enabled = true;
        }

        private void llEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(_person.PersonId);
            frm.OnPersonDataSaved += (sender, e) => { LoadData(e.PersonId); };
            frm.ShowDialog();
            LoadData(_person);
        }

        private void ctrlPersonDetails_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
        }
    }
}
