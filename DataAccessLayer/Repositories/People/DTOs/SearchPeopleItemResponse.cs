using DataAccessLayer.Repositories.People.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.People.DTOs
{
    public class SearchPeopleItemResponse
    {
        public string FullName { get; set; }

        public string? Address { get; set; }

        public string? NationalId { get; set; }

        public string? Phone { get; set; }

        public string? AlternatePhone { get; set; }

        public bool IsActive { get; set; }

        public long PersonId { get; set; }

        public enPersonType PersonType { get; set; }
    }
}
