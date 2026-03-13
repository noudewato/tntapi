using System;
using System.Collections.Generic;

namespace SIPSale.Domain.Entities;

public partial class AuditTrail
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string TableName { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? RecordedAt { get; set; }
}
