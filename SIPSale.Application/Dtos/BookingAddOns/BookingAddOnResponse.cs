namespace SIPSale.Application.Dtos.BookingAddOns;

public class BookingAddOnResponse
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int AddOnId { get; set; }
    
    public string AddOnName { get; set; } = null!;

    public int? AddOnOptionId { get; set; }

    public int? Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public int? UpdatedBy { get; set; }
    
    public int? CurrencyId { get; set; }
    
    public string? CurrencyName { get; set; }

}