namespace SIPSale.Application.Dtos.BookingTypes;

public class BookingTypesResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool HasPrice { get; set; }

    public bool RequiresContact { get; set; }

    public int? MaxGuests { get; set; }

    public int? UpdatedBy { get; set; }
    
    public string? UpdatedByName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public decimal? DefaultPrice { get; set; }
    
    public int? CurrencyId { get; set; }
    
}