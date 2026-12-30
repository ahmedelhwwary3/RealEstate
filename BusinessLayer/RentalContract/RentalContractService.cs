

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.Users;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.Receipts;
using RepositoryLayer.Repositories.RentalContracts;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.RentalInstallments;
using System.Diagnostics.Contracts;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using BusinessLayer.ReceiptAllocation;

namespace BusinessLayer.RentalContract;

public class RentalContractService : IRentalContractService
{
    private readonly IRentalContractRepository _repo;
    private readonly IRentalInstallmentRepository _rentalInstallmentRepo;
    private readonly IReceiptAllocationRepository  _receiptAllocationRepo ;
    private readonly IReceiptAllocationService _receiptAllocationService;
    private readonly IReceiptRepository _receiptRepo;
    private readonly IUserRepository _userRepo;

    public RentalContractService(
        IRentalContractRepository repo,
        IRentalInstallmentRepository rentalInstallmentRepo,
        IReceiptRepository receiptRepo,
        IReceiptAllocationRepository receiptAllocationRepo,
        IUserRepository userRepo,
        IReceiptAllocationService receiptAllocationService)
    {
        _repo = repo;
        _rentalInstallmentRepo = rentalInstallmentRepo;
        _receiptRepo = receiptRepo;
        _receiptAllocationRepo = receiptAllocationRepo;
        _receiptAllocationService = receiptAllocationService;
        _userRepo = userRepo;
    }

    public IsSuccessAddResponse Add(AddRentalContractRequest request)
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
        _repo.Add(contract);
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = contract.RentalContractId,
            IsSuccess = true,
            Message = "تم إضافة عقد الإيجار بنجاح."
        };
    }
     
    public IsSuccessResponse Update(UpdateRentalContractRequest request)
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

        var contract = _repo.GetWithRecieptAndInstallments(request.RentalContractId);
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
            int affectedRows = _repo.SaveChanges();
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

    public GetRentalContractByIdResponse? GetContractById(long rentalContractId)
    {
        return _repo.GetContractById(rentalContractId);
    
    }

    public List<RentalContractItemResponse> SearchRentalContracts(SearchRentalInstallmentsRequest request)
    {
        return _repo.SearchRentalContracts(request);
    }

    public GetRentalContractActionDataResponse? GetContractActionDataById(long Id)
    {
        return _repo.GetContractActionDataById(Id);
    }
      
    public IsSuccessResponse DeliverApartment(DeliverRentalContarctApartmentRequest request)
    {
        var contract = _repo.Find(request.RentalContractId); 
        if (contract == null)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل  تسليم الشقة.العقد غير موجود."
            };
        }
        if (contract.DeliveryDate != null)
        {
            return new IsSuccessResponse
            {
                IsSuccess=false,
                Message= "فشل  تسليم الشقة للمؤجر. الشقة مسلمة بالفعل."
            };
        }
        contract.DeliveryDate = request.DeliveryDate;
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow;
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess=true,
            Message="تم تسليم الشقة للمؤجر بنجاح."
        };
    }

    public IsSuccessResponse SettleDeposit(RentalContractDepositSettlementRequest request)
    {
        var contract = _repo.Find(request.RentalContractId);
        if (contract== null)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل  تسوية التأمين.العقد غير موجود."
            };
        }

        contract.DepositSettlementDate = request.DepositSettlementDate;
        contract.DepositRefundedAmount = request.DepositRefundedAmount;   
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow; 
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تسوية مبلغ التأمين بنجاح."
        };
    }

    public IsSuccessResponse ReturnApartment(ReturnRentalContractRequest request)
    {
        var contract = _repo.Find(request.RentalContractId);
        if (contract == null)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل إرجاع الشقة.العقد غير موجود."
            };
        }
        if (contract.ReturnDate != null)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل إرجاع الشقة.تم إرجاع الشقة بالفعل."
            };
        }
        contract.ReturnDate = request.ReturnDate;
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow;
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم استلام الشقة من العميل بنجاح."
        };
    }

    public IsSuccessResponse Terminate(TerminateRentalContarctRequest request)
    {
        var contract = _repo.Find(request.RentalContractId);
        if (contract == null)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل إنهاء العقد.العقد غير موجود."
            };
        }
        if (contract.ActualTerminationDate != null || contract.ReturnDate!=null)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل إنهاء العقد.الشقة تم إرجاعها أو العقد تم انهاؤه."
            };
        }
        contract.ActualTerminationDate = request.ActualTerminateDate;
        contract.ModifiedBy = request.UserId;
        contract.ModifiedAt = DateTime.UtcNow;
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم إيقاف العقد مبكرا بنجاح."
        };
    }

    public IsSuccessResponse DeleteWithRecieptsAndInstalllments(long rentalContractId, long userId)
    {
        bool isAdmin =_userRepo.GetUserType(userId)==enUserType.Admin;
        if(!isAdmin)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.المستخدم الحالي لا يملك صلاحية الحذف."
            };
        try
        {
            var contract = _repo.GetWithRecieptAndInstallments(rentalContractId);
            if (contract == null)
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "فشل الحذف.عقد الإيجار غير موجود."
                };

            _repo.ChangeAutoDetectChangesStatus(false);
            foreach (var allocation in contract.ReceiptAllocations)
            {
                _receiptAllocationRepo.Delete(allocation);
                _receiptRepo.Delete(allocation.Receipt);
            }
            foreach (var installment in contract.RentalInstallments)
            {
                foreach (var allocation in installment.ReceiptAllocations)
                { 
                    _receiptAllocationRepo.Delete(allocation);
                    _receiptRepo.Delete(allocation.Receipt);
                }
                _rentalInstallmentRepo.Delete(installment);
            }
            _repo.Delete(contract);
            _repo.ChangeAutoDetectChangesStatus(true);
            int affectedRows = _repo.SaveChanges();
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

    public enRentalContractStatus? GetContractStatus(long rentalContractId)
    {
        return _repo.GetContractStatus(rentalContractId);
    }

    public GetRentalContractWithInstallmentsResponse? GetContractWithInstallments(long rentalContractId)
    {
        return _repo.GetContractWithInstallments(rentalContractId);
    }

    public GetDepositsSummaryResponse? GetDepositsSummary()
    {
        return _repo.GetDepositsSummary();
    }
      
    public bool HasDueAmount(long rentalContractId)
    {
        return _repo.HasDueAmount(rentalContractId);
    }

    public bool HasDepositAnyPayment(long rentalContractId)
    {
        return _repo.HasDepositAnyPayment(rentalContractId); 
    }

    public decimal GetDepositPaidAmount(long rentalContractId)
    {
        return _repo.GetDepositPaidAmount(rentalContractId);  
    }
}
