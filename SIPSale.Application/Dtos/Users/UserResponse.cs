namespace SIPSale.Application.Dtos.Users;

public class UserResponse
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public bool? IsAdmin { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Password { get; set; }

    public int? UpdatedBy { get; set; }
    
    public string? UpdatedByName { get; set; }

}