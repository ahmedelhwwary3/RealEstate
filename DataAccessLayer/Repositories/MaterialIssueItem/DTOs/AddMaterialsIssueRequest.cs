using DataAccessLayer.Repositories.Items.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.MaterialIssueItem.DTOs
{
    public class AddMaterialsIssueRequest
    {
        public List<AddSelectedItemRequest> Materials { get; set; }

        public long UserId { get; set; }
        public string Notes { get; set; }
        public DateOnly IssueDate { get; set; }
        public long? ApartmentId { get; set; }
        public long BuildingId { get; set; } 
    }
}
