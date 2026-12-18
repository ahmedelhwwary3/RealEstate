using DataAccessLayer.Entities;

using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.People.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.People
{
    public class PersonRepository : Repository<Person>, IPersonRepository
    {
        public PersonRepository(RealEstateDbContext context) : base(context)
        {
        }

        public bool ExistsByNationalId(string nationalId)
        {
            return Context.People
                .Where(p => p.NationalId == nationalId)
                .Any();
        }

        public bool ExistsByPhone(string phone)
        {
            return Context.People
                .Where(p => p.Phone == phone)
                .Any();
        }

        public GetPersonByIdResponse? GetById(long personId)
        {
            return Context.People
               .AsNoTracking()
               .Where(p => p.PersonId == personId)
               .Select(p => new GetPersonByIdResponse
               {
                   PersonId = p.PersonId,
                   FullName = p.FullName,
                   Phone = p.Phone,
                   AlternatePhone = p.AlternatePhone,
                   Address = p.Address,
                   IsActive = p.IsActive,
                   NationalId = p.NationalId,
                   Notes = p.Notes,
                   PersonType=p.PurchaseInvoices.Any() &&( p.SalesContracts.Any() ||p.RentalContracts.Any())?enPersonType.CustomerAndSupplier:
                   p.PurchaseInvoices.Any()?enPersonType.Supplier : (p.SalesContracts.Any() || p.RentalContracts.Any())?enPersonType.Customer:
                   enPersonType.NotDefined
               })
               .SingleOrDefault();
        } 

        public GetPersonByIdResponse?  GetByNationalId(string nationalId)
        {
            return Context.People
                .AsNoTracking()
                .Where(p => p.NationalId == nationalId)
                .Select(p => new GetPersonByIdResponse
                {
                    PersonId = p.PersonId,
                    FullName = p.FullName,
                    Phone = p.Phone,
                    AlternatePhone = p.AlternatePhone,
                    Address = p.Address,
                    IsActive = p.IsActive,
                    NationalId = p.NationalId,
                    Notes = p.Notes
                })
                .SingleOrDefault();
        }

        public GetPersonByIdResponse? GetByPhone(string phone)
        {
            return Context.People
                  .AsNoTracking()
                  .Where(p => p.Phone == phone)
                  .Select(p => new GetPersonByIdResponse
                  {
                      PersonId = p.PersonId,
                      FullName = p.FullName,
                      Phone = p.Phone,
                      AlternatePhone = p.AlternatePhone,
                      Address = p.Address,
                      IsActive = p.IsActive,
                      NationalId = p.NationalId,
                      Notes = p.Notes
                  })
                  .SingleOrDefault();
        }

        public List<SearchPeopleItemResponse> SearchPeople(
            SearchPeopleRequest request)
        {
            var query = Context.People
                .AsNoTracking()
                .Where(p =>
                (
                    string.IsNullOrEmpty(request.SearchText)
                    || p.FullName.Contains(request.SearchText)
                    || (p.NationalId != null && p.NationalId.Contains(request.SearchText))
                    || p.Phone.Contains(request.SearchText)
                    || (p.AlternatePhone != null && p.AlternatePhone.Contains(request.SearchText))
                )
                &&
                (request.IsActive == null || p.IsActive == request.IsActive)
            );

            var classifiedQuery = query.Select(p => new SearchPeopleItemResponse
            {
                FullName = p.FullName,
                Address = p.Address,
                NationalId = p.NationalId,
                Phone = p.Phone,
                AlternatePhone = p.AlternatePhone,
                IsActive = p.IsActive,
                PersonId = p.PersonId,

                PersonType =
                    (p.SalesContracts.Any() || p.RentalContracts.Any())
                    &&
                    (p.PurchaseInvoices.Any() || p.SupplierPayments.Any())
                        ? enPersonType.CustomerAndSupplier

                    : (p.SalesContracts.Any() || p.RentalContracts.Any())
                        ? enPersonType.Customer

                    : (p.PurchaseInvoices.Any() || p.SupplierPayments.Any())
                        ? enPersonType.Supplier

                    : enPersonType.NotDefined
            });

            if (request.PersonType !=null)
            {
                classifiedQuery = classifiedQuery.Where(
                    p => p.PersonType == request.PersonType
                );
            }

            return classifiedQuery.ToList();
        }

    }
}
