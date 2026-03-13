namespace SIPSale.Application.Dtos.Currency;

public class CurrencyResponse
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Symbol { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal? ExchangeRateToBase { get; set; }

    public bool? IsBaseCurrency { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int UpdatedBy { get; set; }
    
    public string updatedByName { get; set; } = null!;
}