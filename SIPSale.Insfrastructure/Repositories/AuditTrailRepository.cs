using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class AuditTrailRepository : GenericRepository<AuditTrail>, IAuditTrailRepository
{
    
    
    public AuditTrailRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<AuditTrail>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(AuditTrailRepository));
            throw;
        }
    }
    
    public override async Task<AuditTrail?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(AuditTrailRepository));
            throw;
        }
    }
    
    
    public override async Task<bool> Add(AuditTrail auditTrailEntity)
    {
        try
        {
            await _dbSet.AddAsync(auditTrailEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(AuditTrailRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(AuditTrail auditTrailEntity)
    {
        try
        {
            _dbSet.Update(auditTrailEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(AuditTrailRepository));
            throw;
        }
    }
    
    public  async Task<bool> Delete(int id)
    {
        try
        {
            var entity = await GetById(id);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(AuditTrailRepository));
            throw;
        }
    }
}