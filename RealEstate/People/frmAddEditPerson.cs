using BusinessLayer.Person;
using BusinessLayer.Users;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.People
{
    public partial class frmAddEditPerson : frmBase
    {
        private enFormMode _mode;
        public event EventHandler<PersonDataSavedEventArgs> OnPersonDataSaved;
        public class PersonDataSavedEventArgs : EventArgs
        {
            public long PersonId { get; set; }
            public PersonDataSavedEventArgs()
            {

            }
        }
        private long? _personId = null;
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

        private async void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            SetDefaultData();
            if (_mode == enFormMode.Edit)
            {
                await LoadDataAsync();
            }
        }

        private void SetDefaultData()
        {
            SetTitle();
            txtAlternatePhone.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtNotes.Clear();
            txtAddress.Clear();
            txtNationalId.Clear();
            chkIsActive.Checked = true;
        }

        private async Task LoadDataAsync()
        {
            var person = await _personService.GetByIdAsync(_personId.Value);
            if (person == null)
            {
                MessageBox.Show(Messages.PersonNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }
            txtAlternatePhone.Text = person.AlternatePhone;
            txtFullName.Text = person.FullName;
            txtPhone.Text = person.Phone;
            txtNotes.Text = person.Notes;
            chkIsActive.Checked = person.IsActive;
            txtNationalId.Text = person.NationalId;
            txtAddress.Text = person.Address;
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ?
                Messages.AddPerson : Messages.UpdatePerson;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_mode == enFormMode.Edit)
            {
                var editRequest = new UpdatePersonRequest
                {
                    PersonId = _personId.Value,
                    IsActive = chkIsActive.Checked,
                    FullName = txtFullName.Text.Trim(),
                    AlternatePhone = txtAlternatePhone.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Address = txtNotes.Text.Trim(),
                    CreatedByUserId = Session.User.UserId,
                    Notes = txtNotes.Text.Trim(),
                    NationalId = txtNationalId.Text.Trim()

                };
                var editResponse = await _personService.UpdateAsync(editRequest);
                if (!editResponse.IsSuccess)
                {
                    MessageBox.Show(editResponse.Message,
                    Messages.FailCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    return;
                }
                OnPersonDataSaved?.Invoke(this, new PersonDataSavedEventArgs { PersonId = _personId.Value });
                MessageBox.Show(editResponse.Message,
                Messages.SuccessCaption,
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Information);
                frmAddEditPerson_Load(null, null);
                return;
            }


            var addRequest = new AddPersonRequest
            {
                IsActive = chkIsActive.Checked,
                FullName = txtFullName.Text.Trim(),
                AlternatePhone = txtAlternatePhone.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtNotes.Text.Trim(),
                CreatedByUserId = Session.User.UserId,
                NationalId = txtNationalId.Text.Trim(),
                Notes = txtNotes.Text.Trim()
            };
            var response = await _personService.AddAsync(addRequest);
            if (!response.IsSuccess)
            {
                MessageBox.Show(response.Message,
                Messages.FailCaption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }
            OnPersonDataSaved?.Invoke(this, new PersonDataSavedEventArgs { PersonId = response.Id });
            MessageBox.Show(response.Message,
            Messages.SuccessCaption,
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
            _mode = enFormMode.Edit;
            _personId = response.Id;
            frmAddEditPerson_Load(null, null);
        }

        private void txtFullName_Validating(object sender, CancelEventArgs e)
        {
            if (!string.Equals(txtFullName.Text, txtFullName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFullName, Messages.RequiredField);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFullName, string.Empty);
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (!string.Equals(txtPhone.Text, txtPhone.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, Messages.RequiredField);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, string.Empty); 
            }

            if (!Regex.IsMatch(txtPhone.Text.Trim(), GlobalFormats.Phone))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, Messages.InvalidPhoneNumber);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, string.Empty);
            }

            var uniqueResult = _personService.IsPhoneUnique(txtPhone.Text.Trim(),_personId);
            if(!uniqueResult.IsSuccess)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, uniqueResult.Message);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, string.Empty);
            }
        }

        private void txtNationalId_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNationalId.Text.Trim()))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalId, string.Empty); 
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalId, Messages.RequiredField);
                return;
            }

            var response = _personService.IsNationalIdUnique(txtNationalId.Text.Trim(), _personId);
            if (!response.IsSuccess)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalId, Messages.NationalIdNotUnique);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalId, string.Empty);
            }
        }

        private void txtAlternatePhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAlternatePhone.Text.Trim()))
                return;

            if (txtAlternatePhone.Text.Trim() == txtPhone.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAlternatePhone, Messages.AlternatePhoneAndPhoneAreIdentcal);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAlternatePhone, string.Empty);
            }
             
            if (!Regex.IsMatch(txtAlternatePhone.Text.Trim(), GlobalFormats.Phone))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAlternatePhone, Messages.InvalidPhoneNumber);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAlternatePhone, string.Empty);
            } 
        }
    }
}
