using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class BookingAddOn
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int AddOnId { get; set; }

    public int? AddOnOptionId { get; set; }

    public int? Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public int? UpdatedBy { get; set; }

    public int? CurrencyId { get; set; }

    public virtual AddOn AddOn { get; set; } = null!;

    public virtual AddOnOption? AddOnOption { get; set; }

    public virtual Booking Booking { get; set; } = null!;

    public virtual Currency? Currency { get; set; }

    public virtual User? UpdatedByNavigation { get; set; }
}
