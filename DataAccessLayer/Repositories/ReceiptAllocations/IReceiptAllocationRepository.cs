using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

namespace RepositoryLayer.Repositories.ReceiptAllocations
{
    public interface IReceiptAllocationRepository : IRepository<ReceiptAllocation>
    {
        Task<List<RecieptItemResponse>> SearchReceiptsAsync(SearchRecieptRequest request);
        Task<enReceiptAllocationType?> GetAllocationTypeAsync(long apartmentId);
        Task<long?> GetNextSequence();
    }
}
