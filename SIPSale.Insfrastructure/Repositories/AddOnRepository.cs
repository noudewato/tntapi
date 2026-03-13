using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class AddOnRepository : GenericRepository<AddOn>, IAddOnRepository
{
    
    public AddOnRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<AddOn>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(AddOnRepository));
            throw;
        }
    }
    
    public override async Task<AddOn?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(AddOnRepository));
            throw;
        }
    }
    
    
    public override async Task<bool> Add(AddOn addOnEntity)
    {
        try
        {
            await _dbSet.AddAsync(addOnEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(AddOnRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(AddOn addOnEntity)
    {
        try
        {
            _dbSet.Update(addOnEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(AddOnOptionRepository));
            throw;
        }
    }
    
    public override async Task<bool> Delete(AddOn addOnEntity)
    {
        try
        {
            _dbSet.Remove(addOnEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(AddOnOptionRepository));
            throw;
        }
    }
}