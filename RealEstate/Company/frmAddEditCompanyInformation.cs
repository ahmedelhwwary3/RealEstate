using BusinessLayer.CompanyInformation;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.CompanyInformation.DTOs;
using DataAccessLayer.Repositories.VVVVVV.CompanyInformation.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using RealEstate.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Company
{
    public partial class frmAddEditCompanyInformation : frmBase
    {
        protected readonly ICompanyInformationService _companyService;
        private string _logoPath;
        public frmAddEditCompanyInformation()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void frmCompanyInformation_Load(object sender, EventArgs e)
        {
            SetDefaultData();
            var companyInfo = await _companyService.GetInformationAsync();
            if (companyInfo == null)
                return;

            LoadDataAsync(companyInfo);
        }

        private void SetDefaultData()
        {
            txtAddress.Clear();
            txtCompanyName.Clear();
            txtMainPhone.Clear();
            txtSubPhone.Clear();
            llRemoveImage.Visible = false;
            llSetImage.Visible = true; 
        }

        private void LoadDataAsync(GetCompanyInformationResponse info)
        {
            txtAddress.Text = info.Address;
            txtCompanyName.Text = info.CompanyName;
            txtMainPhone.Text = info.MainPhone;
            txtSubPhone.Text = info.SecondaryPhone;
            _logoPath = info.LogoPath;

        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()||!HandlePersonImage())
                return;

            var request = new SaveCompanyInformationRequest
            {
                Address=txtAddress.Text.Trim(),
                CompanyName=txtCompanyName.Text.Trim(),
                LogoPath=_logoPath, 
            };
            var response = await _companyService.SaveCompanyInformationAsync(request);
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
            frmCompanyInformation_Load(null, null);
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
                    DeleteImageFile();
                ///Handle 1.removed
                //If Image was "removed" , so the Image is already handeled => "" ::return true;
                //Here we ensure for safety that Compiler will understand that :
                //If ImageLocation==null <-- is the same as --> ImageLocation==""
                if (string.IsNullOrEmpty(pbLogo.ImageLocation))
                {
                   _logoPath= string.Empty;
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

        void DeleteImageFile()
        {
            if (File.Exists(_logoPath))
                File.Delete(_logoPath);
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
    }
}
