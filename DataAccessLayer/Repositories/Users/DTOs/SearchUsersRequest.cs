using DataAccessLayer.Enums;
using DataAccessLayer.Enums.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Users.DTOs
{
    public class SearchUsersRequest
    {
        public enUserTypeFIlter UserType { get; set; }
        public enRecordStatusFilter Status { get; set; }
        public string SearchText { get; set; }
    }
}
