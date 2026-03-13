using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class AddOnOptionRepository : GenericRepository<AddOnOption>, IAddOnOptionRepository
{
    
    public AddOnOptionRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<AddOnOption>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(AddOnOptionRepository));
            throw;
        }
    }
    
    
    public override async Task<AddOnOption?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(AddOnOptionRepository));
            throw;
        }
    }
    
    
    public override async Task<bool> Add(AddOnOption addOnOptionEntity)
    {
        try
        {
            await _dbSet.AddAsync(addOnOptionEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(AddOnOptionRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(AddOnOption addOnOptionEntity)
    {
        try
        {
            _dbSet.Update(addOnOptionEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(AddOnOptionRepository));
            throw;
        }
    }
    
    public override async Task<bool> Delete(AddOnOption addOnOptionEntity)
    {
        try
        {
            _dbSet.Remove(addOnOptionEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(AddOnOptionRepository));
            throw;
        }
    }
}