using aiqfome.Domain.Repositories.Interfaces;
using aiqfome.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace aiqfome.Infra.Repository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly Context _context;
        private readonly DbSet<T> _dbSet;

        public BaseRepository(Context context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task Adicionar(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<T> Obter(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task Remover(object id)
        {
            var entity = await Obter(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
