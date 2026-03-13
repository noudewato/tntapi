namespace SIPSale.Application.Dtos.AddOns;

public class AddOnDto
{
    public int? Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Type { get; set; }

    public bool? IsPackage { get; set; }

    public decimal? BasePrice { get; set; }

    public string? ImageUrl { get; set; }

    public int? UpdatedBy { get; set; }
    
    public int? currencyId { get; set; }
}