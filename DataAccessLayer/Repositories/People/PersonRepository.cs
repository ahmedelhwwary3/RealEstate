using DataAccessLayer.Enums;

using DataAccessLayer.Repositories.People.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.People
{
    public class PersonRepository : Repository< Entities.Person>, IPersonRepository
    {
        public PersonRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request)
        {
            var query=   Context.People.Where(p =>
            (string.IsNullOrEmpty(request.SearchText)
            || p.FullName.Contains(request.SearchText)
            || p.NationalId.Contains(request.SearchText)
            || p.Phone.Contains(request.SearchText)
            || p.AlternatePhone.Contains(request.SearchText))
            &&
            (request.IsActive == null || p.IsActive == request.IsActive)
            );

            var customerQuery= query
                .Where(p => p.SalesContracts.Count() > 0 || p.RentalContracts.Count() > 0)
                .Select(p => new SearchPeopleItemResponse
                {
                    FullName = p.FullName,
                    Address = p.Address,
                    NationalId = p.NationalId,
                    Phone = p.Phone,
                    AlternatePhone = p.AlternatePhone,
                    IsActive = p.IsActive,
                    PersonId = p.PersonId,
                    PersonType = enPersonType.Customer
                });

            var supplierQuery = query 
                .Where(p => p.PurchaseInvoices.Count() > 0 || p.SupplierPayments.Count() > 0)
                .Select(p=>new SearchPeopleItemResponse
                {
                    FullName = p.FullName,
                    Address = p.Address,
                    NationalId = p.NationalId,
                    Phone = p.Phone,
                    AlternatePhone = p.AlternatePhone,
                    IsActive = p.IsActive,
                    PersonId = p.PersonId,
                    PersonType = enPersonType.Supplier
                });

            var filteredQuery = request.PersonType switch
            {
                enPersonType.Customer => customerQuery,
                enPersonType.Supplier => supplierQuery,
                _ => customerQuery.Concat(supplierQuery)
            };

            return await filteredQuery.ToListAsync();
        }
    }
}
