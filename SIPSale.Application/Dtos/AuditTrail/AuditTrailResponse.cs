namespace SIPSale.Application.Dtos.AuditTrail;

public class AuditTrailResponse
{
    public int Id { get; set; }

    public int? UserId { get; set; }
    
    public string UserName { get; set; } = null!;

    public string TableName { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? RecordedAt { get; set; }
}