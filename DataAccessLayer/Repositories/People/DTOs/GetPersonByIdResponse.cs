using DataAccessLayer.Repositories.People.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.People.DTOs
{
    public class GetPersonByIdResponse
    { 
        public long PersonId { get; set; }
        public string FullName { get; set; }  
        public string Phone { get; set; } 
        public string? AlternatePhone { get; set; }  
        public string? Address { get; set; }  
        public bool IsActive { get; set; }
        public string? NationalId { get; set; }
        public string? Notes { get; set; }
        public enPersonType PersonType { get; set; }

    }
}
