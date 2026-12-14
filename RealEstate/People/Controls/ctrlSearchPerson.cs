using BusinessLayer.Helpers;
using BusinessLayer.Person;
using ClosedXML.Excel;
using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.People.Enums;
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
        private bool _isLoading = false;
        public class PersonFoundEventArgs : EventArgs
        {
            public long PersonId { get; set; }
        }

        public bool SearchEnabled
        {
            get => pnlSearch.Enabled;
            set
            {
                pnlSearch.Enabled = value;
            }
        }

        public string SearchText
        {
            get => txtSearchText.Text.Trim();

            set
            {
                txtSearchText.Text = value;
            }
        }

        private IPersonService _personService;
        public ctrlSearchPerson()
        {
            InitializeComponent();
            if (Program.ServiceProvider == null)
                return;

            _personService = Program.ServiceProvider
                .GetRequiredService<IPersonService>();
        }

        public Button SearchButton
        {
            get => btnSearch;
            set { btnSearch = value; }
        }

        private void ctrlSearchPerson_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
        }

        public void LoadData(GetPersonByIdResponse person)
        {
            ctrlPersonDetails1.LoadData(person);
        }

        public void LoadData(long personId)
        {
            ctrlPersonDetails1.LoadData(personId);
        }

        private void SetDefaultValues()
        {
            _isLoading = false;
            ctrlPersonDetails1.SetDefaultValues();
            cbSearchFilter.FillComboBox<enSearchPersonFilter>();
            cbSearchFilter.SelectedIndex = cbSearchFilter
                .FindString(enSearchPersonFilter.PersonId.GetDisplayName());
            txtSearchText.Clear();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_isLoading || string.IsNullOrEmpty(txtSearchText.Text.Trim()))
                return;

            _isLoading = true;
            GetPersonByIdResponse? person;
            string search = txtSearchText.Text.Trim();
            switch (cbSearchFilter.MapEnumValue<enSearchPersonFilter>())
            {
                case enSearchPersonFilter.NationalId:
                    {
                        person = _personService.GetByNationalId(search);
                        break;
                    }
                case enSearchPersonFilter.Phone:
                    {
                        person = _personService.GetByPhone(search);
                        break;
                    }
                default:
                    {
                        person = _personService.GetById(Convert.ToInt64(txtSearchText.Text.Trim()));
                        break;
                    }
            }

            _isLoading = false;
            if (person == null)
            {
                MessageBox.Show(Messages.PersonNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            OnPersonFound?.Invoke(this, new PersonFoundEventArgs { PersonId = person.PersonId });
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

            e.Handled = !char.IsDigit(e.KeyChar);
            if (e.Handled)
            {
                SystemSounds.Beep.Play();
            }
        }

        private void pnlSearch_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
