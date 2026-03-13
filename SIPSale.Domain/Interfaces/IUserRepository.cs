using SIPSale.Domain.Entities;

namespace SIPSale.Domain.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<LoginResponse?> Login(string email, string password);
    
    Task<User> GetByEmail(string email);
}

public class LoginResponse
{
    public string Token { get; set; }
    public User UserData { get; set; }
    
    
}