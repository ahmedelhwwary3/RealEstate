using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class SearchItemsRequest
    {
        public string SearchText { get; set; }
        public bool? IsActive { get; set; }
        public enItemCategory? Category { get; set; }
    }
}
