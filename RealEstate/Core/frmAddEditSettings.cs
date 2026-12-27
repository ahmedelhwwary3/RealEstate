using BusinessLayer.Settings;
using DataAccessLayer.Repositories.Setting.DTOs;
using DataAccessLayer.Repositories.Settings.Enums;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using RealEstate.Properties;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.Core
{
    public partial class frmAddEditSettings : frmBase
    {
        private string _logoPath; 

        public frmAddEditSettings()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren() || !HandlePersonImage())
                return;

            int selectedHour = Convert.ToInt32(cbBackupTime.SelectedValue);
            TimeOnly backupTime = new TimeOnly(selectedHour, 0);
            var request = new SaveSettingsRequest()
            {
                Address = txtAddress.Text.Trim(),
                CompanyName = txtCompanyName.Text.Trim(),
                LogoPath = _logoPath,
                BackupTime = backupTime,
                MainPhone = txtMainPhone.Text.Trim(),
                ModifiedBy = Session.User.UserId,
                SecondaryPhone = txtSecondaryPhone.Text.Trim()
            };
            if (chkAdminAutoLock.Checked)
            {
                request.AdminAutoLockMinutes = (short)nudAdminAutoLock.Value;
            }
            if (chkEmployeeAutoLock.Checked)
            {
                request.EmployeeAutoLockMinutes = (short)nudEmployeeAutoLock.Value;
            }

            var response = _settingsService.Save(request);
            if (!response.IsSuccess)
            {
                MessageBox.Show(response.Message,
                  Messages.FailCaption,
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(response.Message,
                       Messages.SuccessCaption,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

            if (MessageBox.Show(
                Messages.RestartRequired,
                Messages.RestartRequiredCaption,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                Application.Exit();
            }
            frmSettings_Load(null, null);
        }

        private bool HandlePersonImage()
        {
            //Image has been (removed or changed or Added)
            //if AddNew::_PersonImage=""

            ///3 expected cases:
            //1.Person has Image and Location does not have (Remove)
            //2.Person has Image and Location has another one(Changed)
            //3.Person does not have image and Location has (Added)
            if (_logoPath != pbLogo.ImageLocation)
            {
                //Delete the old image from disk if changed or removed
                if (!string.IsNullOrEmpty(_logoPath))
                    ImageHandler.DeleteImageFile(_logoPath);
                ///Handle 1.removed
                //If Image was "removed" , so the Image is already handeled => "" ::return true;
                //Here we ensure for safety that Compiler will understand that :
                //If ImageLocation==null <-- is the same as --> ImageLocation==""
                if (string.IsNullOrEmpty(pbLogo.ImageLocation))
                {
                    _logoPath = string.Empty;
                    return true;
                }
                ///Handle 2.Change or 3.Added
                string SourceFilePath = pbLogo.ImageLocation.ToString();

                if (ImageHandler.CopyImageToImagesFile(ref SourceFilePath))
                {
                    _logoPath = SourceFilePath;
                    return true;
                }
                else
                    return false;
            }
            //Image was not changed or removed or added
            //(Same Image State will be saved)
            return true;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSettings_Load(object sender, EventArgs e)
        {
            SetDefaultData();
            var settings = _settingsService.GetSettings();
            if (settings == null)
                return;

            LoadData(settings);
        }

        private void LoadData(GetSettingsResponse settings)
        {
            txtAddress.Text = settings.Address;
            txtCompanyName.Text = settings.CompanyName;
            txtMainPhone.Text = settings.MainPhone;
            txtSecondaryPhone.Text = settings.SecondaryPhone;
            _logoPath = settings.LogoPath;
            chkAdminAutoLock.Checked = settings.AdminAutoLockMinutes != null;
            chkEmployeeAutoLock.Checked = settings.EmployeeAutoLockMinutes != null;
            DisplayNumericUpDowns();
            nudAdminAutoLock.Value = (short)(settings?.AdminAutoLockMinutes ?? AutoLockManager.AdminDefaultValue);
            nudEmployeeAutoLock.Value = (short)(settings?.EmployeeAutoLockMinutes ?? AutoLockManager.EmployeeDefaultValue);
            cbBackupTime.SelectedIndex = (short)settings.BackupTime.Hour;
            if (!string.IsNullOrEmpty(settings.LogoPath))
            {
                pbLogo.ImageLocation = settings.LogoPath;
                llRemoveImage.Visible = true;
            }
            else
            {
                pbLogo.Image = Resources.logo_placeholer;
                llRemoveImage.Visible = false;
            }

        }

        private void SetDefaultData()
        {
            txtAddress.Clear();
            txtCompanyName.Clear();
            txtMainPhone.Clear();
            txtSecondaryPhone.Clear();
            llRemoveImage.Visible = false;
            llSetImage.Visible = true;
            FillBackupHoursInCombobox();
            nudAdminAutoLock.Maximum = 120;
            nudEmployeeAutoLock.Maximum = 60;
            chkAdminAutoLock.Checked = true;
            chkEmployeeAutoLock.Checked = true;
            nudAdminAutoLock.Value = AutoLockManager.AdminDefaultValue;
            nudEmployeeAutoLock.Value = AutoLockManager.EmployeeDefaultValue;
            DisplayNumericUpDowns();
        }

        private void DisplayNumericUpDowns()
        {
            nudAdminAutoLock.Enabled = chkAdminAutoLock.Checked;
            nudEmployeeAutoLock.Enabled = chkEmployeeAutoLock.Checked;
        }

        private void FillBackupHoursInCombobox()
        {
            cbBackupTime.DataSource = Enum.GetValues(typeof(enBackupHour))
                .Cast<enBackupHour>()
                .Select(hour => new
                {
                    Value = (int)hour,
                    Text = $"{(int)hour:00}:00"
                })
                .ToList();

            cbBackupTime.DisplayMember = "Text";
            cbBackupTime.ValueMember = "Value";
            cbBackupTime.SelectedIndex = 0;
        }

        private void txtCompanyName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCompanyName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCompanyName, Messages.RequiredField);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCompanyName, string.Empty);
            }
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.DefaultExt = ".jpg";
            openFileDialog1.Filter = "Image Files|*.png;*.jpg;*.jpeg";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.Title = "اختر صورة";
            openFileDialog1.FileName = string.Empty;

            openFileDialog1.InitialDirectory = ImageHandler.ImagesLocation;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog1.FileName;

                pbLogo.ImageLocation = imagePath;
                llRemoveImage.Visible = pbLogo.ImageLocation != null;
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbLogo.ImageLocation = null;
            pbLogo.Image = Resources.logo_placeholer;
            llRemoveImage.Visible = false;
        }

        private void chkAdminAutoLock_CheckedChanged(object sender, EventArgs e)
        {
            nudAdminAutoLock.Enabled = !nudAdminAutoLock.Enabled;
        }

        private void chkEmployeeAutoLock_CheckedChanged(object sender, EventArgs e)
        {
            nudEmployeeAutoLock.Enabled = !nudEmployeeAutoLock.Enabled;
        } 
    }
}
