

using Azure.Core;
using BusinessLayer.Receipt;
using BusinessLayer.ReceiptAllocation;
using BusinessLayer.SaleInstallment;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using RepositoryLayer.Repositories.ReceiptAllocations;
using RepositoryLayer.Repositories.SaleInstallments;
using RepositoryLayer.Repositories.SalesContracts;

namespace BusinessLayer.SalesContract;

public class SalesContractService : ISalesContractService
{
    private readonly ISalesContractRepository _repo;
    private readonly IReceiptAllocationRepository _receiptAllocationService;
    private readonly ISaleInstallmentRepository _saleInstallmentService;

    public SalesContractService(
        ISalesContractRepository repo,
        IReceiptAllocationRepository receiptAllocationService,
        ISaleInstallmentRepository saleInstallmentService)
    {
        _repo = repo;
        _receiptAllocationService = receiptAllocationService;
        _saleInstallmentService = saleInstallmentService;
    }

    public async Task<IsSuccessAddResponse> AddAsync(AddSaleContractRequest request)
    {
        //if (request.Amount <= 0)
        //    return new IsSuccessAddResponse
        //    {
        //        IsSuccess = false,
        //        Message = "يجب أن يكون المبلغ أكبر من صفر."
        //    };

        //var contract = new DataAccessLayer.Entities.Expense
        //{ 
        //};

        //await _repo.AddAsync(contract);
        //int rowsAffected = await _repo.SaveChangesAsync();
        //return new IsSuccessAddResponse
        //{
        //    Id = contract.ExpenseId,
        //    IsSuccess = true,
        //    Message = "تم إضافة عقد البيع بنجاح."
        //};
        return null;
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

    public async Task<GetSaleContractsPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request)
    {
        return await _repo.GetPeriodAsync(request);
    }

    public async Task<List<SaleContractItemResponse>> SearchSalesContractsInPeriodAsync(SearchSalesContractsRequest request)
    {
        return await _repo.SearchSalesContractsInPeriodAsync(request);
    }

    public Task<IsSuccessResponse> UpdateAsync(UpdateSaleContractRequest request)
    {
        //if (request.Amount <= 0)
        //    return new IsSuccessAddResponse
        //    {
        //        IsSuccess = false,
        //        Message = "يجب أن يكون المبلغ أكبر من صفر."
        //    };

        //var expense = await _repo.FindAsync(request.ExpenseId);
        //expense.Amount = request.Amount;
        //expense.ApartmentId = request.ApartmentId;
        //expense.ModifiedAt = DateTime.UtcNow;
        //expense.ModifiedBy = request.UserId;
        //expense.Description = request.Description;
        //expense.BuildingId = request.BuidlingId;
        //expense.Category = request.Category;
        //expense.ExpenseDate = request.ExpenseDate;

        //int rowsAffected = await _repo.SaveChangesAsync();
        //return new IsSuccessAddResponse
        //{
        //    Id = expense.ExpenseId,
        //    IsSuccess = true,
        //    Message = "تم تعديل عقد البيع بنجاح."
        //};
        return null;
    }
}
