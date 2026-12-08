using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class TerminateRentalContarctRequest
    {
        public DateOnly ActualTerminateDate { get; set; }
        public long UserId { get; set; }
        public long RentalContractId { get; set; }
    }
}
