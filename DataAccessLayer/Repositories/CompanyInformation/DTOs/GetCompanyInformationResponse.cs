using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.CompanyInformation.DTOs
{
    public class GetCompanyInformationResponse
    {  
        public string CompanyName { get; set; } = null!;

        public string? Address { get; set; }

        public string? MainPhone { get; set; }

        public string? SecondaryPhone { get; set; }

        public string? LogoPath { get; set; }
    }
}
