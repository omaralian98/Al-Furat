using Al_Furat.Server.Data;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class GenericService<TEntity>(ApplicationDbContext context) : GenericService<TEntity, TEntity>(context, x => x)
    where TEntity : Entity;

public class GenericService<TEntity, TDto>(ApplicationDbContext context, Func<TEntity, TDto> converter) : IGenericService<TEntity, TDto>
    where TEntity : Entity
{
    protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();

    public virtual async Task<List<TDto>> GetAllAsync() => await DbSet.Select(x => converter(x)).ToListAsync();

    public virtual async Task<TDto?> GetByIdAsync(int id)
    {
        var entity = await DbSet.FindAsync(id);
        return entity is null ? default : converter(entity);
    }

    public virtual async Task<TDto> CreateAsync(TEntity entity)
    {
        await DbSet.AddAsync(entity);
        await context.SaveChangesAsync();
        return converter(entity);
    }

    public virtual async Task<TDto> UpdateAsync(TEntity entity)
    {
        DbSet.Update(entity);
        await context.SaveChangesAsync();
        return converter(entity);
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var entity = await DbSet.FindAsync(id);
        if (entity is null)
        {
            return false;
        }
        
        DbSet.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public virtual async Task<bool> ExistsAsync(int id) => await GetByIdAsync(id) is not null;
} 
 
 
 