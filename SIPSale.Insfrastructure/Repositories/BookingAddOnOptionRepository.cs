using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class BookingAddOnOptionRepository: GenericRepository<BookingAddOnOption>, IBookingAddOnOptionRepository
{
    
    public BookingAddOnOptionRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<BookingAddOnOption>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(BookingAddOnOptionRepository));
            throw;
        }
    }
    
    public override async Task<BookingAddOnOption?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(BookingAddOnOptionRepository));
            throw;
        }
    }
    
    public override async Task<bool> Add(BookingAddOnOption bookingAddOnOptionEntity)
    {
        try
        {
            await _dbSet.AddAsync(bookingAddOnOptionEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(BookingAddOnOptionRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(BookingAddOnOption bookingAddOnOptionEntity)
    {
        try
        {
            _dbSet.Update(bookingAddOnOptionEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(BookingAddOnOptionRepository));
            throw;
        }
    }
    
    public override async Task<bool> Delete(BookingAddOnOption bookingAddOnOptionEntity)
    {
        try
        {
            _dbSet.Remove(bookingAddOnOptionEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(BookingAddOnOptionRepository));
            throw;
        }
    }
    
}