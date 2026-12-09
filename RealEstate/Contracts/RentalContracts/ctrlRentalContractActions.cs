using BusinessLayer.Helpers;
using BusinessLayer.RentalContract;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Helpers;
using RealEstate.Properties;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Contracts.RentalContracts
{
    public partial class ctrlRentalContractActions : UserControl
    {
        public event EventHandler OnClose; 
        protected IRentalContractService _rentalContractService;
        public enum enAction
        {
            [Display(Name = "تسليم الشقة للعميل")]
            Deliver = 1,

            [Display(Name = "استلام الشقة من العميل")]
            Return = 2,
            [Display(Name = "إنهاء العقد مبكرا")]
            Terminate = 3,
            [Display(Name = "تسوية مبلغ التأمين")]
            DepositSettlement = 4
        }

        private enAction _action = enAction.Deliver;

        public enAction Action
        {
            get => _action;
            set
            {
                _action = value;
                lblTitle.Text = value.GetDisplayName();
                pbAction.Image = value switch
                {
                    enAction.DepositSettlement => Resources.settlement,
                    enAction.Return => Resources.Deliver3,
                    enAction.Terminate => Resources.Terminate,
                    _ => Resources.Deliver
                };

                switch (value)
                {
                    case enAction.Deliver:
                    default:
                        {
                            pbAction.Image = Resources.Deliver;
                            lblAction.Text = "تاريخ التسليم";
                            break;
                        }
                    case enAction.DepositSettlement:
                        {
                            pbAction.Image = Resources.deposit256;
                            lblAction.Text = "تاريخ التسوية";
                            lblDepositRefundedAmount.Visible = true;
                            txtDepositRefundedAmount.Visible = true;
                            break;
                        }
                    case enAction.Return:
                        {
                            pbAction.Image = Resources.return256;
                            lblAction.Text = "تاريخ الإرجاع";
                            break;
                        }
                    case enAction.Terminate:
                        {
                            pbAction.Image = Resources.Terminate;
                            lblAction.Text = "تاريخ الأيقاف";
                            break;
                        }
                }
            }
        }
         

        public ctrlRentalContractActions()
        {
            InitializeComponent();
            if (Program.ServiceProvider == null)
                return;

            _rentalContractService =
                Program.ServiceProvider.GetRequiredService<IRentalContractService>();
        }

        private long _rentalContractId;

        public async Task LoadActionData(enAction action, long rentalContractId)
        {
            _rentalContractId = rentalContractId;
            Action = action;
            var actionData = await _rentalContractService.GetContractActionDataByIdAsync(rentalContractId);
            if (actionData == null)
            {
                MessageBox.Show(
                    Messages.RentalContractNotFoundText,
                    Messages.NotFoundCaption
                    , MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            lblStatus.Text = actionData.Status.GetDisplayName();
            lblApartmentNumber.Text = actionData.ApartmentNumber;
            lblBuildingName.Text = actionData.BuildingName;
            lblContractDate.Text = actionData.ContractDate.ToString();
            lblStartDate.Text = actionData.StartDate.ToString();
            lblEndDate.Text = actionData.EndDate.ToString();
        }

         

        private void btnClose_Click(object sender, EventArgs e)
        {
            OnClose?.Invoke(this, EventArgs.Empty);
        }

        private void txtDepositRefundedAmount_Validating(object sender, CancelEventArgs e)
        {
            if (_action != enAction.DepositSettlement)
                return;

            if (string.IsNullOrEmpty(txtDepositRefundedAmount.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDepositRefundedAmount, Messages.AmountMustBePositive);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDepositRefundedAmount, string.Empty);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            var date = DateOnly.FromDateTime(dtpActionDate.Value);
            var response = new IsSuccessResponse();
            switch (_action)
            {
                case enAction.Deliver:
                default:
                    {
                        var request = new DeliverRentalContarctApartmentRequest
                        {
                            DeliveryDate = date,
                            UserId = Session.User.UserId,
                            RentalContractId=_rentalContractId
                        };
                        response = await _rentalContractService.DeliverApartmentAsync(request);
                        break;
                    }
                case enAction.DepositSettlement:
                    {
                        var request = new RentalContractDepositSettlementRequest
                        {
                            DepositSettlementDate = date,
                            UserId = Session.User.UserId,
                            RentalContractId = _rentalContractId,
                            DepositRefundedAmount = Convert.ToInt64(txtDepositRefundedAmount.Text.Trim())
                        };
                        response = await _rentalContractService.SettleDepositAsync(request);
                        break;
                    }
                case enAction.Return:
                    {
                        var request = new ReturnRentalContractRequest
                        {
                            ReturnDate = date,
                            UserId = Session.User.UserId,
                            RentalContractId = _rentalContractId
                        };
                        response = await _rentalContractService.ReturnApartmentAsync(request);
                        break;
                    }
                case enAction.Terminate:
                    {
                        var request = new TerminateRentalContarctRequest
                        {
                            ActualTerminateDate = date,
                            UserId = Session.User.UserId,
                            RentalContractId = _rentalContractId
                        };
                        response = await _rentalContractService.TerminateAsync(request);
                        break;
                    }
            }
             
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
            await LoadActionData(_action, _rentalContractId);
            btnSave.Enabled = false;
        }
    }
}
 
