using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class BookingTypeRepository : GenericRepository<BookingType>, IBookingTypeRepository
{
    
    public BookingTypeRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<BookingType>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(BookingTypeRepository));
            throw;
        }
    }
    
    public override async Task<BookingType?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(BookingTypeRepository));
            throw;
        }
    }
    
    public override async Task<bool> Add(BookingType bookingTypeEntity)
    {
        try
        {
            await _dbSet.AddAsync(bookingTypeEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(BookingTypeRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(BookingType bookingTypeEntity)
    {
        try
        {
            _dbSet.Update(bookingTypeEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(BookingTypeRepository));
            throw;
        }
    }
    
    public override async Task<bool> Delete(BookingType bookingTypeEntity)
    {
        try
        {
            _dbSet.Remove(bookingTypeEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(BookingTypeRepository));
            throw;
        }
    }
}