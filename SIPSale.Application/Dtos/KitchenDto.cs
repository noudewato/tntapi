namespace SIPSale.Application.Dtos;

public class KitchenDto
{       
        public int transactionId { get; set; }
        public string LocationName { get; set; }
        public string OrderNumber { get; set; }
        public string ProductName { get; set; }
        
        public string KitchenName { get; set; }
        public int Quantity { get; set; }
        public DateTime TranDate { get; set; }
        
        public bool? IsProcessed { get; set; }
        public DateTime? IsProcessedAt { get; set; }
        public bool? IsDelivered { get; set; }
        
        public DateTime? IsDeliveredAt { get; set; }
}


