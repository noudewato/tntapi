using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class AddOnOption
{
    public int Id { get; set; }

    public int AddOnId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    public int? UpdatedBy { get; set; }

    public int? CurrencyId { get; set; }

    public virtual AddOn AddOn { get; set; } = null!;

    public virtual ICollection<BookingAddOnOption> BookingAddOnOptions { get; set; } = new List<BookingAddOnOption>();

    public virtual ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();

    public virtual Currency? Currency { get; set; }

    public virtual User? UpdatedByNavigation { get; set; }
}
