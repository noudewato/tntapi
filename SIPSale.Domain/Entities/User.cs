using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public bool? IsAdmin { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Password { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<AddOnOption> AddOnOptions { get; set; } = new List<AddOnOption>();

    public virtual ICollection<AddOn> AddOns { get; set; } = new List<AddOn>();

    public virtual ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();

    public virtual ICollection<Booking> BookingUpdatedByNavigations { get; set; } = new List<Booking>();

    public virtual ICollection<Booking> BookingUsers { get; set; } = new List<Booking>();

    public virtual ICollection<GalleryImage> GalleryImages { get; set; } = new List<GalleryImage>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
