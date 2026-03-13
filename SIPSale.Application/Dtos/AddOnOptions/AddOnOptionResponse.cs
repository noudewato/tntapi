namespace SIPSale.Application.Dtos.AddOns;

public class AddOnOptionResponse
{
    public int Id { get; set; }

    public int AddOnId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    public int? UpdatedBy { get; set; }
    
    public string? UpdatedByName { get; set; }
    
    public int? currencyId { get; set; }
    public string? currencyName { get; set; }

}