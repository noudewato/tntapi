using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class Payment
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public decimal? AmountPaid { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? TransactionReference { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual Booking Booking { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }
}
