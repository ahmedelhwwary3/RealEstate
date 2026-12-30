

using Azure.Core;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.RentalContracts;
using RepositoryLayer.Repositories.RentalInstallments;
using RepositoryLayer.Repositories.SaleInstallments;
using RepositoryLayer.Repositories.SalesContracts;
using System.Diagnostics.Contracts;

namespace BusinessLayer.ReceiptAllocation;

public class ReceiptAllocationService : IReceiptAllocationService
{
    private readonly IReceiptAllocationRepository _repo; 
    private readonly ISalesContractRepository _salesContractRepo;
    private readonly ISaleInstallmentRepository _saleInstallmentRepo;
    private readonly IRentalContractRepository _rentalContractRepo;
    private readonly IRentalInstallmentRepository _rentalInstallmentRepo;

    public ReceiptAllocationService(
        IReceiptAllocationRepository repo,
        ISalesContractRepository salesContractRepo,
        ISaleInstallmentRepository saleInstallmentRepo,
        IRentalContractRepository rentalContractRepo,
        IRentalInstallmentRepository rentalInstallmentRepo )
    {
        _repo = repo;
        _salesContractRepo = salesContractRepo;
        _saleInstallmentRepo = saleInstallmentRepo;
        _rentalContractRepo = rentalContractRepo;
        _rentalInstallmentRepo = rentalInstallmentRepo; 
    }

    public string? GenerateReceiptNumber(DateOnly receiptDate)
    {
        var sequence = _repo.GetNextSequence();
        if (sequence == null)
            return null;

        return $"REC-{receiptDate.Year}-{sequence:D6}";

    }
    public AddReceiptAllocationResponse Add(AddReceiptAllocationRequest request)
    {
        var allocation = new DataAccessLayer.Entities.ReceiptAllocation
        {
            AllocationType = request.AllocationType,
            Amount = request.Amount,
            ApartmentId = request.ApartmentId
        };
        string depositSuccessMsg = "تم تسوية مبلغ التأمين و إضافة إيصال التسوية بنجاح.";

        switch (allocation.AllocationType)
        {
            case enReceiptAllocationType.SaleCashPayment:
            default:
                {
                    var saleContractId = _salesContractRepo.GetUnpaidCashContractIdByApartmentId(request.ApartmentId);
                    if (saleContractId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "عقد البيع غير موجود."
                        };

                    allocation.SalesContractId = saleContractId;
                    break;
                }

            case enReceiptAllocationType.SaleDownPayment:
                {
                    var saleContractId = _salesContractRepo.GetUnpaidDownPaymentContractIdByApartmentId(request.ApartmentId);
                    if (saleContractId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "عقد البيع غير موجود."
                        };

                    allocation.SalesContractId = saleContractId;
                    break;
                }
            case enReceiptAllocationType.SaleInstallment:
                {
                    var saleInstallmentId = _saleInstallmentRepo.GetUnpaidInstallmentIdByApartmentId(request.ApartmentId);
                    if (saleInstallmentId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "قسط البيع غير موجود."
                        };
                    allocation.SaleInstallmentId = saleInstallmentId;
                    break;
                }
            case enReceiptAllocationType.PaidRentalDeposit:
                {
                    var rentalContractId = _rentalContractRepo.GetUnpaidDepositContractIdByApartmentId(request.ApartmentId);
                    if (rentalContractId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "عقد الإيجار غير موجود."
                        };
                    allocation.RentalContractId = rentalContractId;
                    break;
                }
            case enReceiptAllocationType.RentalInstallment:
                {
                    var rentalInstallmentId = _rentalInstallmentRepo.GetUnpaidInstallmentIdByApartmentId(request.ApartmentId);
                    if (rentalInstallmentId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "قسط الإيجار غير موجود."
                        };
                    allocation.RentalInstallmentId = rentalInstallmentId;
                    break;
                }
            case enReceiptAllocationType.RentalDepositSettlement:
                {
                    var rentalContractId = _rentalInstallmentRepo.GetUnsettledDepositContractIdByApartmentId(request.ApartmentId);
                    if (rentalContractId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "قسط الإيجار غير موجود."
                        };
                    allocation.RentalContractId = rentalContractId;
                    var contract = _rentalContractRepo.Find(rentalContractId.Value);
                    if (contract == null)
                    {
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "فشل  تسوية التأمين.العقد غير موجود."
                        };
                    }
                    if (contract.DepositSettlementDate != null)
                    {
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "فشل  تسوية التأمين.تم تسوية التأمين بالفعل."
                        };
                    }
                    contract.DepositSettlementDate = request.ReceiptDate;
                    contract.DepositRefundedAmount = request.Amount;
                    contract.ModifiedBy = request.UserId;
                    contract.ModifiedAt = DateTime.UtcNow;
                    break;
                } 
        }

        var receiptNumber = GenerateReceiptNumber(request.ReceiptDate);
        if (string.IsNullOrEmpty(receiptNumber))
            return new AddReceiptAllocationResponse
            {
                IsSuccess = false,
                Message = "فشل إضافة إيصال الدفع.فشل توليد رقم الإيصال." 
            };
        allocation.Receipt = new DataAccessLayer.Entities.Receipt
        {
            CreatedAt = DateTime.UtcNow,
            CreatedBy = request.UserId,
            Notes = request.Notes,
            ReceiptNumber = receiptNumber,
            PersonId = request.PersonId,
            ReceiptDate = request.ReceiptDate
        };
        _repo.Add(allocation);
        int affectedRows = _repo.SaveChanges();
        return new AddReceiptAllocationResponse
        {
            Id = allocation.ReceiptAllocationId,
            IsSuccess = true,
            Message = request.AllocationType == enReceiptAllocationType.RentalDepositSettlement ?
            depositSuccessMsg : "تم إضافة إيصال الدفع بنجاح.",
            ReceiptNumber = receiptNumber
        };
    }
     

    public GetPeriodResponse? GetPeriod(GetReceiptAllocationPeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }

    public List<RecieptItemResponse> SearchReceipts(SearchRecieptRequest request)
    {
        return _repo.SearchReceipts(request);
    }
}
