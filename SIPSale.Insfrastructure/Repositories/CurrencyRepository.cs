using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class CurrencyRepository : GenericRepository<Currency>, ICurrencyRepository
{
    
    
    public CurrencyRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    // Additional methods specific to Currency can be added here
    
    public override async Task<IEnumerable<Currency>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(CurrencyRepository));
            throw;
        }
    }
    
    public override async Task<Currency?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(CurrencyRepository));
            throw;
        }
    }    
    
    public override async Task<bool> Add(Currency currenyEntity)
    {
        try
        {
            await _dbSet.AddAsync(currenyEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(CurrencyRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(Currency currenyEntity)
    {
        try
        {
            _dbSet.Update(currenyEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(CurrencyRepository));
            throw;
        }
    }
    
    
    public override async Task<bool> Delete(Currency currencyEntity)
    {
        try
        {
            _dbSet.Remove(currencyEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(CurrencyRepository));
            throw;
        }
    }
    
}