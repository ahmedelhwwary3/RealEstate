using BusinessLayer.Settings;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Setting.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using RealEstate.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Settings
{
    public partial class frmAddEditSettings : frmBase
    {
        private string _logoPath;
        protected readonly ISystemSettingService _settingsService;
        public frmAddEditSettings()
        {
            InitializeComponent();
            _settingsService = Program.ServiceProvider.GetRequiredService<ISystemSettingService>();
        }

        private async void btnSave_Click(object sender, EventArgs e)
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
            };
            if (chkAdminAutoLock.Checked)
            {
                request.AdminAutoLockMinutes = (short)nudAdminAutoLock.Value;
            }
            if (chkEmploteeAutoLock.Checked)
            {
                request.EmployeeAutoLockMinutes = (short)nudEmployeeAutoLock.Value;
            }
            request.BackupTime = backupTime;
            var response = await _settingsService.SaveAsync(request);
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
            frmSystemSettings_Load(null, null);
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
            else
                //Image was not changed or removed or added
                //(Same Image State will be saved)
                return true;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void frmSystemSettings_Load(object sender, EventArgs e)
        {
            SetDefaultData();
            var settings = await _settingsService.GetSettingsAsync();
            if (settings == null)
                return;

            LoadDataAsync(settings);
        }

        private void LoadDataAsync(GetSettingsResponse settings)
        {
            txtAddress.Text = settings.Address;
            txtCompanyName.Text = settings.CompanyName;
            txtMainPhone.Text = settings.MainPhone;
            txtSubPhone.Text = settings.SecondaryPhone;
            _logoPath = settings.LogoPath;
            chkAdminAutoLock.Checked = settings.AdminAutoLockMinutes != null;
            chkEmploteeAutoLock.Checked = settings.EmployeeAutoLockMinutes != null;
            DisplayNumericUpDowns();
            nudAdminAutoLock.Value = (decimal)settings?.AdminAutoLockMinutes;
            nudEmployeeAutoLock.Value = (decimal)settings?.EmployeeAutoLockMinutes;
            cbBackupTime.SelectedIndex = (short)settings.BackupTime.Hour;
        }

        private void SetDefaultData()
        {
            txtAddress.Clear();
            txtCompanyName.Clear();
            txtMainPhone.Clear();
            txtSubPhone.Clear();
            llRemoveImage.Visible = false;
            llSetImage.Visible = true;
            FillBackupHoursInCombobox();
            nudAdminAutoLock.Maximum = 120;
            nudEmployeeAutoLock.Maximum = 60;
            chkAdminAutoLock.Checked = true;
            chkEmploteeAutoLock.Checked = true;
            nudAdminAutoLock.Value = 15;
            nudEmployeeAutoLock.Value = 10;
            DisplayNumericUpDowns();
        }

        private void DisplayNumericUpDowns()
        {
            nudAdminAutoLock.Enabled = chkAdminAutoLock.Checked;
            nudEmployeeAutoLock.Enabled = chkEmploteeAutoLock.Checked;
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
    }
}
