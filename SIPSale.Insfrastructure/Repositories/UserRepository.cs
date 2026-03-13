using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace SIPSale.Insfrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    
    private readonly IConfiguration _config;
    public UserRepository(ILogger logger, SIPSaleDbContext context, IConfiguration config) : base(logger, context)
    {
        _config = config;
    }

    public override async Task<IEnumerable<User>> GetAll()
    {
        try
        {
            return await _dbSet
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(UserRepository));
            throw;
        }
    }

    public override async Task<User?> GetById(int id)
    {
        try
        {
            return await _dbSet
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} GetById method error", typeof(UserRepository));
            throw;
        }
    }    
    
    public override async Task<bool> Add(User userEntity)
    {
        try
        {
            await _dbSet.AddAsync(userEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(UserRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(User userEntity)
    {
        try
        {
            _dbSet.Update(userEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(UserRepository));
            throw;
        }
    }
    
    public override async Task<bool> Delete(User userEntity)
    {
        try
        {
            _dbSet.Remove(userEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(UserRepository));
            throw;
        }
    }
    
    public async Task<LoginResponse?> Login(string email, string password)
    {
        try
        {
            var userData = await _dbSet
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Email == email && x.Password == password);
            
            if (userData == null)
            {
                _Logger.LogWarning("Login failed for email: {Email}", email);
                return null;
            }
            var token = await GenerateJwtToken(userData.Email);
            _Logger.LogInformation("Login successful for email: {Email}", email);
            
            return new LoginResponse
            {
                UserData = userData,
                Token = token
            };
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Login method error", typeof(UserRepository));
            throw;
        }
    }
    

    public async Task<string> GenerateJwtToken(string identifier)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, identifier),
            }),
            Expires = DateTime.UtcNow.AddMinutes(5),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"]
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return await Task.FromResult(tokenHandler.WriteToken(token));
    }
 
// In UsersRepository class
    public async Task<User> GetByEmail(string email)
    {
        try
        {
            return await _dbSet
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(c => c.Email == email);
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} GetByEmail method error", typeof(UserRepository));
            throw;
        }
    }
}