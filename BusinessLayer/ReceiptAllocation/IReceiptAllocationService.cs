namespace BusinessLayer.ReceiptAllocation;

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

public interface IReceiptAllocationService
{
    Task<List<RecieptItemResponse>> SearchReceiptsAsync(SearchRecieptRequest request);
    Task<AddReceiptAllocationResponse> AddAsync(AddReceiptAllocationRequest request);
}
