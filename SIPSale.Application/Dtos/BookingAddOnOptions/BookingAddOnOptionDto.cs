namespace SIPSale.Application.Dtos.BookingAddOnOptions;

public class BookingAddOnOptionDto
{
    public int? Id { get; set; }

    public int BookingId { get; set; }

    public int AddOnOptionId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }
    
    public int? AddOnId { get; set; }
    
    public int? CurrencyId { get; set; }
}