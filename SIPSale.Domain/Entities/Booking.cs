using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class Booking
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string BookingType { get; set; } = null!;

    public DateTime? CheckInDate { get; set; }

    public DateTime? CheckOutDate { get; set; }

    public int? NumberOfGuests { get; set; }

    public string? Status { get; set; }

    public decimal? TotalPrice { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? EventTitle { get; set; }

    public string? EventDescription { get; set; }

    public DateOnly? PreferredEventDate { get; set; }

    public string? SpecialRequests { get; set; }

    public bool? RequiresFollowUp { get; set; }

    public int? UpdatedBy { get; set; }

    public int? CurrencyId { get; set; }

    public string? VistorName { get; set; }

    public string? VistorPhone { get; set; }

    public string? BookingNumber { get; set; }

    public decimal? AmountPaid { get; set; }

    public string? Reference { get; set; }

    public virtual ICollection<BookingAddOnOption> BookingAddOnOptions { get; set; } = new List<BookingAddOnOption>();

    public virtual ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();

    public virtual Currency? Currency { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual User? UpdatedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
