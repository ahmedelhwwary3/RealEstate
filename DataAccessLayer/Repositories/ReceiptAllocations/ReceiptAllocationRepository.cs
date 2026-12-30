using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.DTOs;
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
        public long? GetNextSequence()
        {
            var connection = Context.Database.GetDbConnection();

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT NEXT VALUE FOR dbo.ReceiptNumberSequence";

            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            var result = command.ExecuteScalar();

            return result == null || result == DBNull.Value
                ? null
                : Convert.ToInt64(result);
        }

        public enReceiptAllocationType? GetAllocationType(long apartmentId)
        {
            return Context.ReceiptAllocations
                .AsNoTracking()
                .Where(a => a.ApartmentId == apartmentId)
                .Select(a => a.AllocationType)
                .FirstOrDefault();
        }
        public List<RecieptItemResponse> SearchReceipts(SearchRecieptRequest request)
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

            return query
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
                .OrderByDescending(a => a.ApartmentId)
                .ThenByDescending(a => a.ReceiptAllocationId) 
                .ToList();
        }

        public GetPeriodResponse? GetPeriod(GetReceiptAllocationPeriodRequest request)
        {
            var query = Context.ReceiptAllocations
                .AsNoTracking()
                .Where(a =>
                    (request.BuildingId == null ||
                     a.Apartment.BuildingId == request.BuildingId)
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
                    ));

            return query.Select(a => new GetPeriodResponse
            {
                MinDate = query.Min(a => a.Receipt.ReceiptDate),
                MaxDate = query.Max(a => a.Receipt.ReceiptDate)
            }).FirstOrDefault();
        }
    }
}
