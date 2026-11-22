using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Sales.DTOs
{
    public sealed class GetSalesOverviewRequest

    {
        /// <summary>
        /// null = all buildings.
        /// </summary>
        public long? BuildingId { get; set; } = null;
    }
}
