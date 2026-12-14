using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

namespace RepositoryLayer.Repositories.ReceiptAllocations
{
    public interface IReceiptAllocationRepository : IRepository<ReceiptAllocation>
    {
        List<RecieptItemResponse> SearchReceipts(SearchRecieptRequest request);
        enReceiptAllocationType? GetAllocationType(long apartmentId);
        long? GetNextSequence();
    }
}
