using DataAccessLayer.Repositories.People.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.People.DTOs
{
    public class SearchPeopleRequest
    {
        public enPersonType? PersonType { get; set; }
        public bool? IsActive { get; set; }
        public string SearchText { get; set; }
    }
}
