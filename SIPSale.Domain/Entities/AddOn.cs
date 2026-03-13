using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class AddOn
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Type { get; set; }

    public bool? IsPackage { get; set; }

    public decimal? BasePrice { get; set; }

    public string? ImageUrl { get; set; }

    public int? UpdatedBy { get; set; }

    public int? CurrencyId { get; set; }

    public virtual ICollection<AddOnOption> AddOnOptions { get; set; } = new List<AddOnOption>();

    public virtual ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();

    public virtual Currency? Currency { get; set; }

    public virtual User? UpdatedByNavigation { get; set; }
}
