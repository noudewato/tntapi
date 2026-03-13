namespace SIPSale.Application.Dtos;

public class DailySaleSummaryDto
{
    public int SalesAgentId { get; set; }
    public string Username { get; set; }
    public DateTime TransactionDate { get; set; }
    public decimal TotalSale { get; set; }  
}