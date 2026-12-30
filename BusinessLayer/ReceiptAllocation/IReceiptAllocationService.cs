namespace BusinessLayer.ReceiptAllocation;

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

public interface IReceiptAllocationService
{
    List<RecieptItemResponse> SearchReceipts(SearchRecieptRequest request);
    AddReceiptAllocationResponse Add(AddReceiptAllocationRequest request);
    GetPeriodResponse? GetPeriod(GetReceiptAllocationPeriodRequest request);
    string? GenerateReceiptNumber(DateOnly receiptDate);
}
