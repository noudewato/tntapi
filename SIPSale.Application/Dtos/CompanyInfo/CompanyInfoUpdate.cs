namespace SIPSale.Application.Dtos.CompanyInfo;

public class CompanyInfoUpdate
{
    public short Id { get; set; }
    
    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }
    
    public string? ImageMeduim { get; set; }
    
    public string? ImageLarge { get; set; }
    
    public string? ColorCode { get; set; }

    public int? CreatedBy { get; set; }
    
    public string? Message { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime ModifiedAt { get; set; }

    public bool? IsActive { get; set; }
}