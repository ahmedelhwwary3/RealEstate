//using DataAccessLayer.Entities;
//using DataAccessLayer.Repositories.CompanyInformation.DTOs;
//using Microsoft.EntityFrameworkCore;

//namespace DataAccessLayer.Repositories.CompanyInformation
//{
//    public class CompanyInformationRepository : Repository<Entities.CompanyInformation>, ICompanyInformationRepository
//    {
//        public CompanyInformationRepository(RealEstateDbContext context) : base(context)
//        {
//        }

//        public async Task<Entities.CompanyInformation?> GetCompanyFullInformationAsync()
//        {
//            return await Context.CompanyInformation.SingleOrDefaultAsync();
//        }

//        public async Task<GetCompanyInformationResponse?> GetCompanyInformationAsync()
//        {
//            return await Context.CompanyInformation
//                .Select(c=>new GetCompanyInformationResponse
//            {
//                    Address=c.Address,
//                    CompanyName=c.CompanyName,
//                    LogoPath=c.LogoPath,
//                    MainPhone=c.MainPhone,
//                    SecondaryPhone=c.SecondaryPhone
//            }).FirstOrDefaultAsync();  
//        }

//        public async Task<bool> IsInitialiInformationAsync()
//        {
//            return await Context.CompanyInformation.AnyAsync();
//        }
//    }
//}
