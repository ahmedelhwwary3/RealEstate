using BusinessLayer.Helpers;
using BusinessLayer.RentalContract;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Helpers;
using RealEstate.Properties;
using RealEstate.Reciepts;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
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
        private long? _apartmentId;
        private long? _buildingId; 
        private long? _personId;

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
                            frmAddReceipt frm = new frmAddReceipt(_buildingId.Value,_apartmentId.Value,_personId.Value);
                            frm.OnDepositSettled +=SetDepositAmount;
                            frm.ShowDialog();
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

        private void SetDepositAmount(object sender,frmAddReceipt.DepositSettlementEventArgs e)
        { 
            LoadActionData(_action, _rentalContractId, _apartmentId, _buildingId, _personId);
            txtDepositRefundedAmount.Text = e.Amount.ToString("N0");
            txtDepositRefundedAmount.Enabled = false;
            btnSave.Enabled = false;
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

        public void LoadActionData(enAction action, long rentalContractId,long? apartmentId,long? buildingId,long? personId)
        {
            _personId = personId;
            _buildingId = buildingId;
            _apartmentId = apartmentId;
            _rentalContractId = rentalContractId;
            var actionData = _rentalContractService.GetContractActionDataById(rentalContractId);
            btnSave.Enabled = IsModifyContractAllowed(actionData.Status);
            Action = action;// must be here to perform settlementReceipt before enabling save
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

        bool IsModifyContractAllowed(enRentalContractStatus status )
        {
            return status switch
            {
                enRentalContractStatus.Upcoming => _action == enAction.Deliver,
                enRentalContractStatus.Active => _action == enAction.Terminate || _action == enAction.Return,
                enRentalContractStatus.Terminated => _action == enAction.Return, 
                enRentalContractStatus.Expired => _action == enAction.Return,
                _ => false
            };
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

        private void btnSave_Click(object sender, EventArgs e)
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
                        response = _rentalContractService.DeliverApartment(request);
                        break;
                    }
                case enAction.DepositSettlement:
                    {
                        //var request = new RentalContractDepositSettlementRequest
                        //{
                        //    DepositSettlementDate = date,
                        //    UserId = Session.User.UserId,
                        //    RentalContractId = _rentalContractId,
                        //    DepositRefundedAmount = decimal.Parse(
                        //    txtDepositRefundedAmount.Text.Trim(),
                        //    System.Globalization.NumberStyles.Number,
                        //    System.Globalization.CultureInfo.InvariantCulture
                        //)
                        //};
                        //response = _rentalContractService.SettleDeposit(request);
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
                        response = _rentalContractService.ReturnApartment(request);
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
                        response = _rentalContractService.Terminate(request);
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
            LoadActionData(_action, _rentalContractId,_apartmentId,_buildingId,_personId);
            btnSave.Enabled = false;
        }
    }
}
 
