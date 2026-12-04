using BusinessLayer.Person;
using ClosedXML.Excel;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.People.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.People.Controls
{
    public partial class ctrlSearchPerson : UserControl
    {
        public event EventHandler<PersonFoundEventArgs> OnPersonFound;
        public class PersonFoundEventArgs:EventArgs
        {
            public long PersonId { get; set; } 
        }
        private  IPersonService _personService; 
        public ctrlSearchPerson( )
        {
            InitializeComponent();
            if (Program.ServiceProvider == null)
                return;

            _personService = Program.ServiceProvider
                .GetRequiredService<IPersonService>();
        }

        private void ctrlSearchPerson_Load(object sender, EventArgs e)
        {
            
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            ctrlPersonDetails1.SetDefaultValues();
            cbSearchFilter.FillComboBox<enSearchPersonFilter>();
            txtSearchText.Clear();
        }


        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearchText.Text.Trim()))
                return;

            GetPersonByIdResponse? person;
            string search = txtSearchText.Text.Trim();
            switch (cbSearchFilter.MapEnumValue<enSearchPersonFilter>())
            {
                case enSearchPersonFilter.NationalId:
                    {
                        person = await _personService.GetByNationalIdAsync(search);
                        break;
                    }
                case enSearchPersonFilter.Phone:
                    {
                        person = await _personService.GetByPhoneAsync(search);
                        break;
                    } 
                default:
                    {
                        person = await _personService.GetByIdAsync(Convert.ToInt64(txtSearchText.Text.Trim()));
                        break;
                    }
            }

            if (person == null)
            {
                MessageBox.Show(Messages.PersonNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error); 
                return;
            }
            OnPersonFound?.Invoke(this,new PersonFoundEventArgs { PersonId=person.PersonId});
            ctrlPersonDetails1.LoadData(person);
        }

        private void txtSearchText_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter || e.KeyChar == (char)(Keys.Back))
            {
                e.Handled = false;//not allowed
                btnSearch.PerformClick();
                return;
            }

            bool isDigit = cbSearchFilter.MapEnumValue<enSearchPersonFilter>() == enSearchPersonFilter.PersonId;
            e.Handled = isDigit ? !char.IsDigit(e.KeyChar) : !char.IsLetter(e.KeyChar); 
            if (e.Handled)
            { 
                SystemSounds.Beep.Play();
            } 
        }

    }
}
