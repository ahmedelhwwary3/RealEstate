

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using RepositoryLayer.Repositories.RentalContracts;
using RepositoryLayer.Repositories.RentalInstallments;
using System.Diagnostics.Contracts;

namespace BusinessLayer.RentalContract;

public class RentalContractService : IRentalContractService
{
    private readonly IRentalContractRepository _repo;
    private readonly IRentalInstallmentRepository _rentalInstallmentRepo;

    public RentalContractService(IRentalContractRepository repo,IRentalInstallmentRepository rentalInstallmentRepo)
    {
        _repo = repo;
        _rentalInstallmentRepo = rentalInstallmentRepo;
    }

    public async Task<IsSuccessAddResponse> AddAsync(AddRentalContractRequest request)
    {
        bool invalidContractDate =
            request.ContractDate < request.FirstDueDate ||
            request.ContractDate < request.StartDate;
        if (invalidContractDate || request.DurationMonths < 1 ||
            request.RentAmount <= 0 || request.SecurityDepositAgreed < 0)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "فشل إضافة عقد الإيجار.بيانات الإدخال غير صحيحة."
            };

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
        var contract = await _repo.FindAsync(request.RentalContractId);
        if (contract == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "عقد الإيجار غير موجود."
            };

        try
        {  
            _repo.ChangeAutoDetectChangesStatus(false);
            var endDate = request.StartDate.AddMonths(contract.DurationMonths);
            contract.StartDate = request.StartDate;
            contract.CreatedAt = DateTime.UtcNow;
            contract.CreatedBy = request.UserId; 
            contract.EndDate = endDate;
            contract.FirstDueDate = request.FirstDueDate;
            contract.Notes = request.Notes;  

            bool isUpdatingInstallments = 
                request.StartDate != contract.StartDate ||
                request.FirstDueDate != contract.FirstDueDate;
            if (isUpdatingInstallments)
            {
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
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل تعديل عقد الإيجار.العقد مرتبط بوصولات دفع."
            };
        }
        _repo.ChangeAutoDetectChangesStatus(false);
        int affectedRows = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تعديل عقد الإيجار بنجاح."
        };
    }

    public async Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId)
    {
        return await _repo.GetContractByIdAsync(rentalContractId);
    
    }

    public async Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request)
    {
        return await _repo.SearchRentalContractsAsync(request);
    }

    public async Task<GetRentalContractActionsResponse?> GetContractActionDataByIdAsync(long Id)
    {
        return await _repo.GetContractActionsByIdAsync(Id);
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
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow; 
        contract.DepositRefundedAmount = request.DepositRefundedAmount;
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
}
