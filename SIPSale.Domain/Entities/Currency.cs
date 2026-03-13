using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class Currency
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Symbol { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal? ExchangeRateToBase { get; set; }

    public bool? IsBaseCurrency { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int UpdatedBy { get; set; }

    public virtual ICollection<AddOnOption> AddOnOptions { get; set; } = new List<AddOnOption>();

    public virtual ICollection<AddOn> AddOns { get; set; } = new List<AddOn>();

    public virtual ICollection<BookingAddOnOption> BookingAddOnOptions { get; set; } = new List<BookingAddOnOption>();

    public virtual ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
