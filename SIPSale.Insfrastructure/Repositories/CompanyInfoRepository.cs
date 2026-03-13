using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class CompanyInfoRepository : GenericRepository<CompanyInfo>, ICompanyInfoRepository
{
    
    public CompanyInfoRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<CompanyInfo>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(CompanyInfoRepository));
            throw;
        }
    }

    public override async Task<CompanyInfo?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(CompanyInfoRepository));
            throw;
        }
    }
    
    //create companyInfo
    
    public override async Task<bool> Add(CompanyInfo companyInfoEntity)
    {
        try
        {
            await _dbSet.AddAsync(companyInfoEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(CompanyInfoRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(CompanyInfo companyInfoEntity)
    {
        try
        {
           var companyInfo = await  _dbSet.FirstOrDefaultAsync(x => x.Id == companyInfoEntity.Id);
           if(companyInfo == null)
               return await Task.FromResult(false);
           
               companyInfo.Id = companyInfoEntity.Id;
                companyInfo.Name = companyInfoEntity.Name;
                companyInfo.Address = companyInfoEntity.Address;
                companyInfo.PhoneNumber = companyInfoEntity.PhoneNumber;
                companyInfo.ColorCode = companyInfoEntity.ColorCode;
                companyInfo.Email = companyInfoEntity.Email;
                companyInfo.CreatedAt = DateTime.Now;
                companyInfo.Message = companyInfoEntity.Message;
                companyInfo.CreatedBy = companyInfoEntity.CreatedBy;
                companyInfo.ModifiedAt = DateTime.Now;
                companyInfo.ModifiedBy = companyInfoEntity.ModifiedBy;
            
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(CompanyInfoRepository));
            throw;
        }
    }
    
    
 
}