namespace SIPSale.Application.Dtos;

public class PrinterDto{
    
    public string? locationName { get; set; }
    
    public string? generateNumber { get; set; }

    public string? receiptNumber { get; set; }
    public string? comment { get; set; }
    public string? printer { get; set; }
    
    public string? phoneNumber { get; set; }

    
    public string? cashierName { get; set; }
    
    public string? saleDate { get; set; }

    public double paidAmount { get; set; }
    
    public double initialAmount { get; set; }

    public double changeAmount { get; set; }
    
    public double salesAmount {get; set; }
    public double subTotalAmount {get; set; }
    public double totalSale {get; set; }
    public double vat {get; set; }
    public int? locationId { get; set; }
    
    // ICollection<TransactionDetailPostDto>
    public ICollection<ProductToPrintDto> productToPrint { get; set; }
    // public ICollection<TaxTableResponse> transactionTaxes { get; set; }
}

public class ProductToPrintDto{
    public string productName { get; set; }
    public double price { get; set; }
    public int quantity { get; set; }
}


public class PrintToKitchenDto{
    public string? receiptNumber { get; set; }
    
    public string? generateNumber { get; set; }

    public string? locationName { get; set; }
    public string? cashierName { get; set; }
    public string? saleDate { get; set; }
    public string? printerName { get; set; }
    public ICollection<ProductToPrintToKitchenDto> productToPrintToKitchen { get; set; }
}


public class ProductToPrintToKitchenDto{
    public string productName { get; set; }
    public string? comment { get; set; }
    public int? quantity { get; set; }
}




