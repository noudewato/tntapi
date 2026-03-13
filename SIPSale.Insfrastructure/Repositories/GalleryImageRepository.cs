using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class GalleryImageRepository : GenericRepository<GalleryImage>, IGalleryImageRepository
{
    
    public GalleryImageRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<GalleryImage>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(GalleryImageRepository));
            throw;
        }
    }
    
    public override async Task<GalleryImage?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(GalleryImageRepository));
            throw;
        }
    }
    
    public override async Task<bool> Add(GalleryImage galleryImageEntity)
    {
        try
        {
            await _dbSet.AddAsync(galleryImageEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(GalleryImageRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(GalleryImage galleryImageEntity)
    {
        try
        {
            _dbSet.Update(galleryImageEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(GalleryImageRepository));
            throw;
        }
    }
    
    public override async Task<bool> Delete(GalleryImage galleryImageEntity)
    {
        try
        {
            _dbSet.Remove(galleryImageEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(GalleryImageRepository));
            throw;
        }
    }
    
}