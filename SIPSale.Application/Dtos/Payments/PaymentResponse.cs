namespace SIPSale.Application.Dtos.Payments;

public class PaymentResponse
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public decimal? AmountPaid { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? TransactionReference { get; set; }

    public int? UpdatedBy { get; set; }
    
    public string? UpdatedByName { get; set; }

}