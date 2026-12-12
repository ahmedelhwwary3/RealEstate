using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace RepositoryLayer.Repositories.ReceiptAllocations
{
    public class ReceiptAllocationRepository : Repository<ReceiptAllocation>, IReceiptAllocationRepository
    {
        public ReceiptAllocationRepository(RealEstateDbContext context) : base(context)
        {
        }
        public async Task<long?> GetNextSequence()
        {
            var connection = Context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.CommandText = "SELECT NEXT VALUE FOR dbo.ReceiptNumberSequence";

            if (connection.State != System.Data.ConnectionState.Open)
                await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return result == null || result == DBNull.Value
                ? null
                : Convert.ToInt64(result);
        }

        public async Task<enReceiptAllocationType?> GetAllocationTypeAsync(long apartmentId)
        {
            return await Context.ReceiptAllocations
                .Where(a => a.ApartmentId == apartmentId)
                .Select(a => a.AllocationType)
                .FirstOrDefaultAsync();
        }
        public async Task<List<RecieptItemResponse>> SearchReceiptsAsync(SearchRecieptRequest request)
        {
            var query = Context.ReceiptAllocations
                .AsNoTracking()
                .Where(a =>
                    (request.BuildingId == null ||
                     a.Apartment.BuildingId == request.BuildingId)
                    &&
                    (request.MinDate == null ||
                     a.Receipt.ReceiptDate >= request.MinDate)
                    &&
                    (request.MaxDate == null ||
                     a.Receipt.ReceiptDate <= request.MaxDate)
                    &&
                    (request.RecieptAllocationType == null ||
                     a.AllocationType == request.RecieptAllocationType)
                    &&
                    (
                        string.IsNullOrEmpty(request.SearchText) ||
                        a.Receipt.ReceiptNumber.Contains(request.SearchText) ||
                        a.Receipt.PersonId.ToString().Contains(request.SearchText) ||
                        a.Receipt.Person.Phone.Contains(request.SearchText) ||
                        a.Receipt.Person.FullName.Contains(request.SearchText)
                    )
                );

            return await query
                .Select(a => new RecieptItemResponse
                {
                    ReceiptAllocationId = a.ReceiptAllocationId,
                    AllocationType = a.AllocationType,
                    ReceiptDate = a.Receipt.ReceiptDate,
                    ReceiptNumber = a.Receipt.ReceiptNumber,
                    Amount = a.Amount,

                    PersonId = a.Receipt.PersonId,
                    FullName = a.Receipt.Person.FullName,

                    BuildingId = a.Apartment.BuildingId,
                    BuildingName = a.Apartment.Building.BuildingName,

                    ApartmentId = a.ApartmentId,
                    ApartmentNumber = a.Apartment.ApartmentNumber
                })
                .OrderByDescending(a => a.ReceiptDate)
                .ThenBy(a => a.BuildingName)
                .ThenBy(a => a.FullName)
                .ToListAsync();
        }
    }
}
