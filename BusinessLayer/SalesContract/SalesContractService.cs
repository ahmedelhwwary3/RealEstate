

using Azure.Core;
using BusinessLayer.Helpers;
using BusinessLayer.Receipt;
using BusinessLayer.ReceiptAllocation;
using BusinessLayer.SaleInstallment;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.Apartments;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.Receipts;
using RepositoryLayer.Repositories.SaleInstallments;
using RepositoryLayer.Repositories.SalesContracts;

namespace BusinessLayer.SalesContract;

public class SalesContractService : ISalesContractService
{
    private readonly ISalesContractRepository _repo;
    private readonly IReceiptAllocationRepository _receiptAllocationService;
    private readonly ISaleInstallmentRepository _saleInstallmentRepo;
    private readonly IApartmentRepository _apartmentRepo;
    private readonly IReceiptRepository _receiptRepo; 
    private readonly IUserRepository _userRepo; 

    public SalesContractService(
        ISalesContractRepository repo,
        IReceiptAllocationRepository receiptAllocationRepo,
        ISaleInstallmentRepository saleInstallmentRepo,
        IApartmentRepository apartmentRepository,
        IReceiptRepository recieptRepo,
        IUserRepository userRepo)
    {
        _repo = repo;
        _receiptAllocationService = receiptAllocationRepo;
        _saleInstallmentRepo = saleInstallmentRepo;
        _apartmentRepo = apartmentRepository;
        _receiptRepo = recieptRepo;
        _userRepo = userRepo;
    }

    public IsSuccessAddResponse Add(AddSaleContractRequest request)
    {
        if ((request.FirstDueDate < request.ContractDate) ||
            (request.ContractPrice <= 0) ||
            (request.DownPayment < 0) ||
            (request.InstallmentCount != null && request.InstallmentCount.Value <= 0)||
            (request.ContractPrice<=request.DownPayment))
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "بيانات الإدخال غير صحيحة."
            };
        }
        DateOnly? expectedHandoverDate = request.FirstDueDate.HasValue ? request.FirstDueDate.Value.AddMonths(request.InstallmentCount.Value):null;
         
        var apartmentBlockStatus = _apartmentRepo.IsBlocked(request.ApartmentId);
        if (apartmentBlockStatus == null)
        {
            return new IsSuccessAddResponse
            {
                IsSuccess=false,
                Message="الشقة غير موجودة."
            };
        }

        if (apartmentBlockStatus != enIsBlockStatus.Available)
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = $"الشقة {apartmentBlockStatus.GetDisplayName()}."
            };
        } 
         
        var contract = new DataAccessLayer.Entities.SalesContract
        {
            ApartmentId=request.ApartmentId,
            AreaAtContract=request.AreaAtContract,
            CreatedAt=DateTime.UtcNow,
            ContractDate= request.ContractDate,
            ContractPrice=request.ContractPrice,
            CreatedBy= request.UserId,
            DownPayment= request.DownPayment,
            Notes=request.Notes,

            PersonId=request.PersonId,

            InstallmentCount=request?.InstallmentCount ,  
            ExpectedHandoverDate = expectedHandoverDate,
            FirstDueDate = request?.FirstDueDate
        };
        
        if (request.InstallmentCount != null || request.FirstDueDate != null)
        { 
            decimal installmentAmount = (request.ContractPrice - request.DownPayment) / (decimal)request.InstallmentCount;
            for (int i = 0; i < request.InstallmentCount  ; i++)
            {
                contract.SaleInstallments.Add(new DataAccessLayer.Entities.SaleInstallment
                {
                    InstallmentNumber=  i+1,
                    Amount= installmentAmount,
                    DueDate=request.FirstDueDate.Value.AddMonths(i) 
                }); 
            }
        }

        _repo.Add(contract);
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = contract.SalesContractId,
            IsSuccess = true,
            Message = "تم إضافة عقد البيع بنجاح."
        }; 
    }

    public IsSuccessResponse DeleteWithRecieptsAndInstalllments(long contractId,long userId)
    {
        bool isAdmin = _userRepo.GetUserType(userId) == enUserType.Admin;
        if (!isAdmin)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.المستخدم الحالي لا يملك صلاحية الحذف."
            };

        try
        {
            var contract = _repo.GetWithRecieptAndInstallments(contractId);
            if(contract == null)
            {
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "عقد البيع غير موجود."
                };
            }

            _repo.ChangeAutoDetectChangesStatus(false);
            foreach (var receiptAllocation in contract.ReceiptAllocations)
            {
                _receiptAllocationService.Delete(receiptAllocation);
                _receiptRepo.Delete(receiptAllocation.Receipt);
            }
            foreach (var installment in contract.SaleInstallments)
            {
                foreach (var allocation in installment.ReceiptAllocations)
                {
                    _receiptAllocationService.Delete(allocation);
                    _receiptRepo.Delete(allocation.Receipt);
                }
                _saleInstallmentRepo.Delete(installment);
            } 
            _repo.Delete(contract);

            _repo.ChangeAutoDetectChangesStatus(true);
            _repo.SaveChanges();
            return new IsSuccessResponse
            {
                IsSuccess = true,
                Message = "تم حذف عقد البيع بنجاح"
            };
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف لأن عقد البيع مرتبط ببيانات أخرى في النظام."
            };
        } 
    }

    public GetContractByIdResponse? GetContractById(long Id)
    {
        return _repo.GetContractById(Id);
    }

    public GetSaleContractWithInstallmentsResponse? GetContractWithInstallments(long saleContractId)
    {
        return _repo.GetContractWithInstallments(saleContractId);
    }

    public GetPeriodResponse? GetPeriod(GetSaleContractsPeriondRequest request)
    {
        return _repo.GetPeriod(request);
    }

    public bool  HasDueAmount(long saleContractId)
    {
        return _repo.HasDueAmount(saleContractId); 
    }

    public List<SaleContractItemResponse> SearchSalesContractsInPeriod(SearchSalesContractsRequest request)
    {
        return _repo.SearchSalesContractsInPeriod(request);
    }

    public IsSuccessResponse Update(UpdateSaleContractRequest request)
    {  
        var contract = _repo.Find(request.SaleContractId);
        contract.ModifiedAt = DateTime.UtcNow;
        contract.ModifiedBy = request.UserId;
        contract.Notes = request.Notes;
        _repo.ChangeAutoDetectChangesStatus(false);
        if (request.InstallmentIntervalMonths != contract.SaleInstallments.Count || request.FirstDueDate != contract.FirstDueDate)
        {
            foreach(var i in contract.SaleInstallments)
            {
                _saleInstallmentRepo.Delete(i);
            }

            decimal installmentAmount = (contract.ContractPrice - contract.DownPayment) / (decimal)request.InstallmentIntervalMonths;
            for (int i = 0; i < request.InstallmentIntervalMonths; i++)
            {
                contract.SaleInstallments.Add(new DataAccessLayer.Entities.SaleInstallment
                {
                    InstallmentNumber = i + 1,
                    Amount = installmentAmount,
                    DueDate = request.FirstDueDate.AddMonths(i)
                });
            }
        }
        contract.ExpectedHandoverDate= request.FirstDueDate.AddMonths(request.InstallmentIntervalMonths);
        _repo.ChangeAutoDetectChangesStatus(true);
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse
        { 
            IsSuccess = true,
            Message = "تم تعديل عقد البيع بنجاح."
        }; 
    }
}
