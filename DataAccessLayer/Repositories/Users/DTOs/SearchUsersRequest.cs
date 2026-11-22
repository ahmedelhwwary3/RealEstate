using DataAccessLayer.Enums;
using DataAccessLayer.Enums.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.User.DTOs
{
    public sealed class SearchUsersRequest
    {
        public enUserTypeFilter UserType { get; set; }
        public enRecordStatusFilter Status { get; set; }
        public string SearchText { get; set; }
    }
}
