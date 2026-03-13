namespace SIPSale.Application.Dtos.AuditTrail;

public class AuditTrailDto
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string TableName { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? RecordedAt { get; set; }
}