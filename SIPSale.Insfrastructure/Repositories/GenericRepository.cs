using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    public readonly ILogger _Logger;
    private readonly SIPSaleDbContext _Context;
    internal DbSet<T> _dbSet;
    private IGenericRepository<T> _genericRepositoryImplementation;

    public GenericRepository( ILogger logger, SIPSaleDbContext context)
    {
        _Context = context;
        _Logger = logger;
        _dbSet = _Context.Set<T>();
    }

    public virtual async Task<IEnumerable<T>> GetAll()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task<T?> GetById(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<T?> GetByShortId(short id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<bool> Add(T entity)
    {
        await _dbSet.AddAsync(entity);
        return true;
    }

    public virtual async Task<bool> Update(T entity)
    {
         _dbSet.Update(entity);
        return true;
    }

    public virtual async Task<bool> Delete(T entity)
    {
         _dbSet.Remove(entity);
        return true;
    }
    
}