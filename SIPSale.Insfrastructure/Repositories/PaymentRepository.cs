using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(ILogger logger, SIPSaleDbContext context) : base(logger, context)
    {
    }

    public override async Task<IEnumerable<Payment>> GetAll()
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
            _Logger.LogError(e, "{Repo} GetAll method error", typeof(PaymentRepository));
            throw;
        }
    }

    public override async Task<Payment?> GetById(int id)
    {
        try
        {
            return await _dbSet
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} GetById method error", typeof(PaymentRepository));
            throw;
        }
    }

    public override async Task<bool> Add(Payment paymentEntity)
    {
        try
        {
            await _dbSet.AddAsync(paymentEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Add method error", typeof(PaymentRepository));
            throw;
        }
    }

    public override async Task<bool> Update(Payment paymentEntity)
    {
        try
        {
            _dbSet.Update(paymentEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Update method error", typeof(PaymentRepository));
            throw;
        }
    }

    public override async Task<bool> Delete(Payment paymentEntity)
    {
        try
        {
            _dbSet.Remove(paymentEntity);
            return true;
        }
        catch (Exception e)
        {
            _Logger.LogError(e, "{Repo} Delete method error", typeof(PaymentRepository));
            throw;
        }
    }
}