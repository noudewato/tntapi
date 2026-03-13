namespace SIPSale.Application.Dtos.Currency;

public class CurrencyDto
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Symbol { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal? ExchangeRateToBase { get; set; }

    public bool? IsBaseCurrency { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int UpdatedBy { get; set; }
}