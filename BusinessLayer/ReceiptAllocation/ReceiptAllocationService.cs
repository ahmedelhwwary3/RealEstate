

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.RentalContracts;
using RepositoryLayer.Repositories.RentalInstallments;
using RepositoryLayer.Repositories.SaleInstallments;
using RepositoryLayer.Repositories.SalesContracts;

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
        IRentalInstallmentRepository rentalInstallmentRepo)
    {
        _repo = repo;
        _salesContractRepo = salesContractRepo;
        _saleInstallmentRepo = saleInstallmentRepo;
        _rentalContractRepo = rentalContractRepo;
        _rentalInstallmentRepo = rentalInstallmentRepo;
    }

    public async Task<AddReceiptAllocationResponse> AddAsync(AddReceiptAllocationRequest request)
    {
        var allocation = new DataAccessLayer.Entities.ReceiptAllocation
        {
            AllocationType = request.AllocationType,
            Amount = request.Amount,
            ApartmentId = request.ApartmentId 
        };

        switch (allocation.AllocationType)
        {
            case enReceiptAllocationType.SaleCashPayment:
            default:
                {
                    var saleContractId= await _salesContractRepo.GetUnpaidCashContractIdByApartmentIdAsync(request.ApartmentId);
                    if (saleContractId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess=false,
                            Message="عقد البيع غير موجود."
                        };

                    allocation.SalesContractId = saleContractId; 
                    break;
                }

            case enReceiptAllocationType.SaleDownPayment:
                {
                    var saleContractId = await _salesContractRepo.GetUnpaidDownPaymentContractIdByApartmentIdAsync(request.ApartmentId);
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
                    var saleInstallmentId = await _saleInstallmentRepo.GetUnpaidInstallmentIdByApartmentIdAsync(request.ApartmentId);
                    if (saleInstallmentId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "قسط البيع غير موجود."
                        };
                    allocation.SaleInstallmentId = saleInstallmentId;
                    break;
                }
            case enReceiptAllocationType.RentalDeposit:
                {
                    var rentalContractId = await _rentalContractRepo.GetUnpaidDepositContractIdByApartmentIdAsync(request.ApartmentId);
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
                    var rentalInstallmentId = await _rentalInstallmentRepo.GetUnpaidInstallmentIdByApartmentIdAsync(request.ApartmentId);
                    if (rentalInstallmentId == null)
                        return new AddReceiptAllocationResponse
                        {
                            IsSuccess = false,
                            Message = "قسط البيع غير موجود."
                        };
                    allocation.RentalInstallmentId = rentalInstallmentId;
                    break;
                }
          }
        var sequence = await _repo.GetNextSequence();
        if (sequence == null)
            return new AddReceiptAllocationResponse
            {
                Id = allocation.ReceiptAllocationId,
                IsSuccess = true,
                Message = "فشل إنشاء رقم الإيصال."
            };  

        var receiptNumber = $"REC-{request.ReceiptDate.Year}-{sequence:D6}";
        allocation.Receipt = new DataAccessLayer.Entities.Receipt
        {
            CreatedAt = DateTime.UtcNow,
            CreatedBy = request.UserId,
            Notes = request.Notes,
            ReceiptNumber = receiptNumber,
            PersonId = request.PersonId,
            ReceiptDate = request.ReceiptDate
        };
        await _repo.AddAsync(allocation);
        int affectedRows = await _repo.SaveChangesAsync();
        return new AddReceiptAllocationResponse
        {
            Id = allocation.ReceiptAllocationId,
            IsSuccess = true,
            Message = "تم إضافة إيصال الدفع بنجاح.",
            ReceiptNumber= receiptNumber
        };
    }
      
    public async Task<List<RecieptItemResponse>> SearchReceiptsAsync(SearchRecieptRequest request)
    {
        return await _repo.SearchReceiptsAsync(request);
    }
}
