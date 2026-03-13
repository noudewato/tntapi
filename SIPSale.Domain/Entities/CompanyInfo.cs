using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class CompanyInfo
{
    public short Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? ImageMeduim { get; set; }

    public string? ImageLarge { get; set; }

    public string? Message { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public bool TaxInclusive { get; set; }

    public string? ColorCode { get; set; }

    public int? Vdata { get; set; }
}
