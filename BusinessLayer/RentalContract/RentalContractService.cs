

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.Users;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.Receipts;
using RepositoryLayer.Repositories.RentalContracts;
using DataAccessLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.RentalInstallments;
using System.Diagnostics.Contracts;
using DataAccessLayer.Repositories.RentalContracts.Enums;

namespace BusinessLayer.RentalContract;

public class RentalContractService : IRentalContractService
{
    private readonly IRentalContractRepository _repo;
    private readonly IRentalInstallmentRepository _rentalInstallmentRepo;
    private readonly IReceiptAllocationRepository  _receiptAllocationRepo ;
    private readonly IReceiptRepository _receiptRepo;
    private readonly IUserRepository _userRepo;

    public RentalContractService(
        IRentalContractRepository repo,
        IRentalInstallmentRepository rentalInstallmentRepo,
        IReceiptRepository receiptRepo,
        IReceiptAllocationRepository receiptAllocationRepo,
        IUserRepository userRepo)
    {
        _repo = repo;
        _rentalInstallmentRepo = rentalInstallmentRepo;
        _receiptRepo = receiptRepo;
        _receiptAllocationRepo = receiptAllocationRepo;
        _userRepo = userRepo;
    }

    public async Task<IsSuccessAddResponse> AddAsync(AddRentalContractRequest request)
    {
        bool invalidContractDate =
          request.FirstDueDate < request.StartDate ||
          request.StartDate < request.ContractDate;
        if (invalidContractDate || request.DurationMonths < 1 ||
            request.RentAmount <= 0 || request.SecurityDepositAgreed < 0)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "فشل إضافة عقد الإيجار.بيانات الإدخال غير صحيحة."
            };

        _repo.ChangeAutoDetectChangesStatus(false);
        var endDate = request.StartDate.AddMonths(request.DurationMonths);
        var contract = new DataAccessLayer.Entities.RentalContract
        {
            StartDate = request.StartDate,
            CreatedAt = DateTime.UtcNow,
            ApartmentId = request.ApartmentId,
            CreatedBy = request.UserId,
            ContractDate = request.ContractDate, 
            RentAmount = request.RentAmount,
            SecurityDepositAgreed = request.SecurityDepositAgreed,
            EndDate = endDate,
            DurationMonths = request.DurationMonths,
            FirstDueDate = request.FirstDueDate,
            Notes = request.Notes,
            PersonId = request.PersonId
        };

        for (int i = 0; i < request.DurationMonths; i++)
        {
            contract.RentalInstallments.Add(
                new DataAccessLayer.Entities.RentalInstallment
                {
                    Amount = request.RentAmount,
                    DueDate = request.FirstDueDate.AddMonths(i),
                    PeriodEndDate = request.StartDate.AddMonths(i + 1),
                    PeriodStartDate = request.StartDate.AddMonths(i),
                    InstallmentNumber = i + 1,
                });
        }
        _repo.ChangeAutoDetectChangesStatus(true); 
        await _repo.AddAsync(contract);
        int affectedRows = await _repo.SaveChangesAsync();
        return new IsSuccessAddResponse
        {
            Id = contract.RentalContractId,
            IsSuccess = true,
            Message = "تم إضافة عقد الإيجار بنجاح."
        };
    }
     
    public async Task<IsSuccessResponse> UpdateAsync(UpdateRentalContractRequest request)
    {
        bool invalidContractDate =
            request.FirstDueDate < request.StartDate ||
            request.StartDate < request.ContractDate;
        if (invalidContractDate)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل إضافة عقد الإيجار.بيانات الإدخال غير صحيحة."
            };

        var contract = await _repo.GetWithRecieptAndInstallmentsAsync(request.RentalContractId);
        if (contract == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "عقد الإيجار غير موجود."
            };

        try
        {  
            _repo.ChangeAutoDetectChangesStatus(false);
            var newEndDate = request.StartDate.AddMonths(contract.DurationMonths);
            var prevStartDate = contract.StartDate;
            var prevFirstDueDate = contract.FirstDueDate;

            contract.StartDate = request.StartDate;
            contract.ModifiedAt = DateTime.UtcNow;
            contract.ModifiedBy = request.UserId; 
            contract.EndDate = newEndDate;
            contract.FirstDueDate = request.FirstDueDate;
            contract.Notes = request.Notes;
            contract.ContractDate = request.ContractDate;

            bool isUpdatingInstallments = 
                request.StartDate != prevStartDate ||
                request.FirstDueDate != prevFirstDueDate;
            if (isUpdatingInstallments)
            {
                if (contract.ReceiptAllocations.Any() || contract.DeliveryDate != null )
                    return new IsSuccessResponse
                    {
                        IsSuccess = false,
                        Message = "فشل تعديل عقد الإيجار.العقد لأنه قد بدأ بالفعل أو مرتبط بوصولات دفع."
                    };

                foreach (var i in contract.RentalInstallments)
                {
                    _rentalInstallmentRepo.Delete(i);
                }

                for (int i = 0; i < contract.DurationMonths; i++)
                {
                    contract.RentalInstallments.Add(
                        new DataAccessLayer.Entities.RentalInstallment
                        {
                            Amount = contract.RentAmount,
                            DueDate = request.FirstDueDate.AddMonths(i),
                            PeriodEndDate = request.StartDate.AddMonths(i + 1),
                            PeriodStartDate = request.StartDate.AddMonths(i),
                            InstallmentNumber = i + 1,
                        });
                }
            }

            _repo.ChangeAutoDetectChangesStatus(true);
            int affectedRows = await _repo.SaveChangesAsync();
            return new IsSuccessResponse
            {
                IsSuccess = true,
                Message = "تم تعديل عقد الإيجار بنجاح."
            };
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل تعديل عقد الإيجار.العقد مرتبط ببيانات أخرى."
            };
        } 
    }

    public async Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId)
    {
        return await _repo.GetContractByIdAsync(rentalContractId);
    
    }

    public async Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request)
    {
        return await _repo.SearchRentalContractsAsync(request);
    }

    public async Task<GetRentalContractActionDataResponse?> GetContractActionDataByIdAsync(long Id)
    {
        return await _repo.GetContractActionDataByIdAsync(Id);
    }
      
    public async Task<IsSuccessResponse> DeliverApartmentAsync(DeliverRentalContarctApartmentRequest request)
    {
        var contract = await _repo.FindAsync(request.RentalContractId);
        contract.DeliveryDate = request.DeliveryDate;
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow;
        int affectedRows = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess=true,
            Message="تم تسليم الشقة للمؤجر بنجاح."
        };
    }

    public async Task<IsSuccessResponse> SettleDepositAsync(RentalContractDepositSettlementRequest request)
    {
        var contract = await _repo.FindAsync(request.RentalContractId);
        contract.DepositSettlementDate = request.DepositSettlementDate;
        contract.DepositRefundedAmount = request.DepositRefundedAmount;
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow; 
        int affectedRows = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تسوية مبلغ التأمين بنجاح."
        };
    }

    public async Task<IsSuccessResponse> ReturnApartmentAsync(ReturnRentalContractRequest request)
    {
        var contract = await _repo.FindAsync(request.RentalContractId);
        contract.ReturnDate = request.ReturnDate;
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow;
        int affectedRows = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم استلام الشقة من العميل بنجاح."
        };
    }

    public async Task<IsSuccessResponse> TerminateAsync(TerminateRentalContarctRequest request)
    {
        var contract = await _repo.FindAsync(request.RentalContractId);
        contract.ActualTerminationDate = request.ActualTerminateDate;
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow;
        int affectedRows = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم إيقاف العقد مبكرا بنجاح."
        };
    }

    public async Task<IsSuccessResponse> DeleteWithRecieptsAndInstalllmentsAsync(long rentalContractId, long userId)
    {
        bool isAdmin =await _userRepo.GetUserTypeAsync(userId)==enUserType.Admin;
        if(!isAdmin)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.المستخدم الحالي لا يملك صلاحية الحذف."
            };
        try
        {
            var contract = await _repo.GetWithRecieptAndInstallmentsAsync(rentalContractId);
            if (contract == null)
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "فشل الحذف.عقد الإيجار غير موجود."
                };

            _repo.ChangeAutoDetectChangesStatus(false);
            foreach (var installment in contract.RentalInstallments)
            {
                foreach (var allocation in contract.ReceiptAllocations)
                {
                    _receiptAllocationRepo.Delete(allocation);
                    _receiptRepo.Delete(allocation.Receipt);
                }
                _rentalInstallmentRepo.Delete(installment);
            }
            _repo.Delete(contract);
            _repo.ChangeAutoDetectChangesStatus(true);
            int affectedRows = await _repo.SaveChangesAsync();
            return new IsSuccessResponse
            {
                IsSuccess = true,
                Message = "تم حذف عقد الإيجار بنجاح."
            };
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف لأن عقد الإيجار مرتبط ببيانات أخرى في النظام."
            };
        }
    }

    public async Task<enRentalContractStatus?> GetContractStatusAsync(long rentalContractId)
    {
        return await _repo.GetContractStatusAsync(rentalContractId);
    }

    public async Task<GetRentalContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long rentalContractId)
    {
        return await _repo.GetContractWithInstallmentsAsync(rentalContractId);
    }

    public async Task<GetDepositsSummaryResponse?> GetDepositsSummaryAsync()
    {
        return await _repo.GetDepositsSummaryAsync();
    }
}
