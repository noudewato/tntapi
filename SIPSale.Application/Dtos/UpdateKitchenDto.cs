namespace SIPSale.Application.Dtos;

public class UpdateKitchenDto
{
        public bool? IsProcessed { get; set; }
        public DateTime? IsProcessedAt { get; set; }
        
        public bool? IsDelivered { get; set; }
        public  DateTime? IsDeliveredAt { get; set; }
}