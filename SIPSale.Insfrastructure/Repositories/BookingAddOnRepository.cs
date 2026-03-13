using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class BookingAddOnRepository : GenericRepository<BookingAddOn>, IBookingAddOnRepository
{
    
    public BookingAddOnRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<BookingAddOn>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(BookingAddOnRepository));
            throw;
        }
    }
    
    public override async Task<BookingAddOn?> GetById(int id)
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
            _Logger.LogError(e, "{Repo} GetById method error", typeof(BookingAddOnRepository));
            throw;
        }
    }
    
    public override async Task<bool> Add(BookingAddOn bookingAddOnEntity)
    {
        try
        {
            await _dbSet.AddAsync(bookingAddOnEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(BookingAddOnRepository));
            throw;
        }
    }
    
    public override async Task<bool> Update(BookingAddOn bookingAddOnEntity)
    {
        try
        {
            _dbSet.Update(bookingAddOnEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(BookingAddOnRepository));
            throw;
        }
    }
    
    public override async Task<bool> Delete(BookingAddOn bookingAddOnEntity)
    {
        try
        {
            _dbSet.Remove(bookingAddOnEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(BookingAddOnRepository));
            throw;
        }
    }
    
}