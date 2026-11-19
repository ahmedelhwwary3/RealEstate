using BusinessLayer.SystemSettings;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Setting.DTOs;
using DataAccessLayer.Repositories.SystemSettings.DTOs;
using DataAccessLayer.Repositories.VVVVVV.Settings.DTOs;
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

namespace RealEstate.Settings
{
    public partial class frmAddEditSystemSettings : frmBase
    {
        protected readonly ISystemSettingService _settingsService;
        public frmAddEditSystemSettings()
        {
            InitializeComponent();
            _settingsService = Program.ServiceProvider.GetRequiredService<ISystemSettingService>();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            int selectedHour = Convert.ToInt32(cbBackupTime.SelectedValue);
            TimeOnly backupTime = new TimeOnly(selectedHour, 0);
            var request = new SaveSystemSettingsRequest();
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

        private void LoadDataAsync(GetSystemSettingsResponse settings)
        {
            chkAdminAutoLock.Checked = settings.AdminAutoLockMinutes != null;
            chkEmploteeAutoLock.Checked = settings.EmployeeAutoLockMinutes != null;
            DisplayNumericUpDowns();
            nudAdminAutoLock.Value = (decimal)settings?.AdminAutoLockMinutes;
            nudEmployeeAutoLock.Value = (decimal)settings?.EmployeeAutoLockMinutes;
            cbBackupTime.SelectedIndex = (short)settings.BackupTime.Hour; 
        }

        private void SetDefaultData()
        {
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
         
    }
}
