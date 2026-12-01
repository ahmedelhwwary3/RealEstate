using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.People.DTOs
{
    public class UpdatePersonRequest
    {
        public long CreatedByUserId { get; set; }
        public long PersonId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? AlternatePhone { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } 
        public string? Notes { get; set; }
        public string? NationalId { get; set; }
    }
}
