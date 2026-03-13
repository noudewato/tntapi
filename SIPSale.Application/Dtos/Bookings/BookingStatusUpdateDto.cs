namespace SIPSale.Application.Dtos.Bookings;

public class BookingStatusUpdateDto
{
    public string Status { get; set; }
    
    public decimal? AmountPaid { get; set; }

    // public string? Reference { get; set; }
}