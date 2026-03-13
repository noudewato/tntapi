namespace SIPSale.Application.Dtos.BookingAddOnOptions;

public class BookingAddOnOptionResponse
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int AddOnOptionId { get; set; }
    
    public string AddOnOptionName { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }
    
    public int? AddOnId { get; set; }
    
    public string AddOnName { get; set; } = null!;
    
    public string? AddOnOptionImageUrl { get; set; }
    
    public int? CurrencyId { get; set; }
    
    public string? CurrencyName { get; set; }
}