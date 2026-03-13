using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class BookingType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool HasPrice { get; set; }

    public bool RequiresContact { get; set; }

    public int? MaxGuests { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public decimal? DefaultPrice { get; set; }

    public int? CurrencyId { get; set; }
}
