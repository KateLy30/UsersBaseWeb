using Microsoft.EntityFrameworkCore;
using System.Threading.Channels;
using WebPractic.Abstractions;

namespace WebPractic.Repository
{
    public class EFRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly DbContext _dataContext;
        public EFRepository(DbContext dataContext) 
        { 
            _dataContext = dataContext;
        }
        public async Task AddAsync(T entity)
        {
            await _dataContext.AddAsync(entity);
            await _dataContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var receivedEntity = await _dataContext.Set<T>().FirstOrDefaultAsync(x => x.Id == id);
            if(receivedEntity != null)
            {
                _dataContext.Set<T>().Remove(receivedEntity);
                await _dataContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dataContext.Set<T>().ToListAsync();
        }

        public async Task<T?> GetAsync(Guid id)
        {
            return await _dataContext.Set<T>().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(T entity)
        {
            var changedEntity =  await _dataContext.Set<T>().FirstOrDefaultAsync(x => x.Id == entity.Id);
            if(changedEntity != null)
            {
                changedEntity = entity;
                await _dataContext.SaveChangesAsync();
            }
        }
    }
}
