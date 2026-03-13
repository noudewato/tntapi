using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class BookingRepository : GenericRepository<Booking>, IBookingRepository
{
    public BookingRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<Booking>> GetAll()
    {
        try
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x=> x.BookingAddOns)
                .Include(x => x.Payments)
                .Include(x => x.BookingAddOnOptions)
                .AsSplitQuery()
                .ToListAsync();
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(BookingRepository));
            throw;
        }
    }

    public override async Task<Booking?> GetById(int id)
    {
        try
        {
            return await _dbSet
                .AsNoTracking()
                .Include(x => x.User)
                .Include(x=> x.BookingAddOns)
                .Include(x => x.Payments)
                .Include(x => x.BookingAddOnOptions)
                .AsSplitQuery()
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} GetById method error", typeof(BookingRepository));
            throw;
        }
    }

    public override async Task<bool> Add(Booking bookingEntity)
    {
        try
        {
            await _dbSet.AddAsync(bookingEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(BookingRepository));
            throw;
        }
    }

    public override async Task<bool> Update(Booking bookingEntity)
    {
        try
        {
            _dbSet.Update(bookingEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(BookingRepository));
            throw;
        }
    }

    public override async Task<bool> Delete(Booking bookingEntity)
    {
        try
        {
            _dbSet.Remove(bookingEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(BookingRepository));
            throw;
        }
    }
}