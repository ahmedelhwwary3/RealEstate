

using Azure.Core;
using BusinessLayer.Helpers;
using BusinessLayer.Receipt;
using BusinessLayer.ReceiptAllocation;
using BusinessLayer.SaleInstallment;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using RepositoryLayer.Repositories.Apartments;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.SaleInstallments;
using RepositoryLayer.Repositories.SalesContracts;

namespace BusinessLayer.SalesContract;

public class SalesContractService : ISalesContractService
{
    private readonly ISalesContractRepository _repo;
    private readonly IReceiptAllocationRepository _receiptAllocationService;
    private readonly ISaleInstallmentRepository _saleInstallmentService;
    private readonly IApartmentRepository _apartmentRepo;

    public SalesContractService(
        ISalesContractRepository repo,
        IReceiptAllocationRepository receiptAllocationService,
        ISaleInstallmentRepository saleInstallmentService,
        IApartmentRepository apartmentRepository)
    {
        _repo = repo;
        _receiptAllocationService = receiptAllocationService;
        _saleInstallmentService = saleInstallmentService;
        _apartmentRepo = apartmentRepository;
    }

    public async Task<IsSuccessAddResponse> AddAsync(AddSaleContractRequest request)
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


        var apartmentBlockStatus = await _apartmentRepo.IsBlocked(request.ApartmentId);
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
            ExpectedHandoverDate = request?.FirstDueDate?.AddMonths(request.InstallmentCount.Value),
            FirstDueDate = request?.FirstDueDate
        };


        await _repo.AddAsync(contract);
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessAddResponse
        {
            Id = contract.SalesContractId,
            IsSuccess = true,
            Message = "تم إضافة عقد البيع بنجاح."
        }; 
    }

    public async Task<IsSuccessResponse> DeleteWithRecieptsAndInstalllmentsAsync(long Id)
    { 
        try
        {
            var contract = await _repo.GetWithRecieptAndInstallmentsAsync(Id);
            if(contract == null)
            {
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "عقد البيع غير موجود."
                };
            }

            _repo.ChangeAutoDetectChangesStatus(false);
            foreach (var receipt in contract.ReceiptAllocations)
            {
                _receiptAllocationService.Delete(receipt);
            }

            foreach (var installment in contract.SaleInstallments)
            {
                foreach (var receipt in installment.ReceiptAllocations)
                {
                    _receiptAllocationService.Delete(receipt);
                }
                _saleInstallmentService.Delete(installment);
            }
            _repo.ChangeAutoDetectChangesStatus(true);
            _repo.Delete(contract);
            await _repo.SaveChangesAsync();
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

    public async Task<GetContractByIdResponse?> GetContractByIdAsync(long Id)
    {
        return await _repo.GetContractByIdAsync(Id);
    }

    public async Task<GetSaleContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long saleContractId)
    {
        return await _repo.GetContractWithInstallmentsAsync(saleContractId);
    }

    public async Task<GetSaleContractsPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request)
    {
        return await _repo.GetPeriodAsync(request);
    }

    public async Task<List<SaleContractItemResponse>> SearchSalesContractsInPeriodAsync(SearchSalesContractsRequest request)
    {
        return await _repo.SearchSalesContractsInPeriodAsync(request);
    }

    public async Task<IsSuccessResponse> UpdateAsync(UpdateSaleContractRequest request)
    {  
        var contract = await _repo.FindAsync(request.SaleContractId); 
        contract.ModifiedAt = DateTime.UtcNow;
        contract.ModifiedBy = request.UserId;
        contract.ExpectedHandoverDate= request.ExpectedHandoverDate;
        contract.Notes = request.Notes; 

        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        { 
            IsSuccess = true,
            Message = "تم تعديل عقد البيع بنجاح."
        }; 
    }
}
