using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.Receipts.DTOs;

namespace RepositoryLayer.Repositories.Receipts
{
    public class ReceiptRepository : Repository<Receipt>, IReceiptRepository
    {
        public ReceiptRepository(RealEstateDbContext context) : base(context)
        {
        }

        public GetReceiptByAllocationIdResponse? GetReceiptByAllocationId(long receiptAllocationId)
        {
            return Context.ReceiptAllocations
                .Where(a => a.ReceiptAllocationId == receiptAllocationId)
                .Select(a => new GetReceiptByAllocationIdResponse
                {
                    AllocationType = a.AllocationType,
                    Amount = a.Amount,
                    ApartmentId = a.ApartmentId,
                    ApartmentNumber=a.Apartment.ApartmentNumber,
                    BuildingName = a.Apartment.Building.BuildingName,
                    PersonId = a.Receipt.PersonId,
                    FullName = a.Receipt.Person.FullName,
                    Notes = a.Receipt.Notes,
                    ReceiptDate = a.Receipt.ReceiptDate,
                    ReceiptNumber = a.Receipt.ReceiptNumber,
                    RentalContractId = a.RentalContractId??a.RentalInstallment.RentalContractId,
                    SalesContractId = a.SalesContractId??a.SaleInstallment.SalesContractId
                }).SingleOrDefault();
        }
    }
}
