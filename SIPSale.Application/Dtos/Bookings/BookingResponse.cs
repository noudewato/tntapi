using SIPSale.Application.Dtos.BookingAddOnOptions;
using SIPSale.Application.Dtos.BookingAddOns;
using SIPSale.Application.Dtos.Payments;

namespace SIPSale.Application.Dtos.Bookings;

public class BookingResponse
{
    public int Id { get; set; }

    public int UserId { get; set; }
    
    public string UserName { get; set; }
    
    public string Email { get; set; }

    public string PhoneNumber { get; set; }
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
    
    public string? UpdatedByName { get; set; }
    
    public int? CurrencyId { get; set; }
    
    
    public string? CurrencyName { get; set; }
    
    public string? VistorName { get; set; }

    public string? VistorPhone { get; set; }

    public string? BookingNumber { get; set; }
    
    public decimal? AmountPaid { get; set; }

    public string? Reference { get; set; }
    
    public ICollection<BookingAddOnResponse> BookingAddOns { get; set; }
    
    public ICollection<BookingAddOnOptionResponse> BookingAddOnOptions { get; set; }

    public ICollection<PaymentResponse> Payments { get; set; }

}