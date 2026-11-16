using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class CompanyInformation
{
    public int CompanyInformationId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? Address { get; set; }

    public string? MainPhone { get; set; }

    public string? SecondaryPhone { get; set; }

    public string? LogoPath { get; set; }

    public DateTime ModifiedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;
}
