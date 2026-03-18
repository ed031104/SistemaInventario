using Infraestructure.DBContext;
using Infraestructure.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Implementation
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly InventarioContext _context;
        public GenericRepository(InventarioContext context) { 
            _context = context;
        }

        public async Task<IQueryable<TEntity>> Consult(Expression<Func<TEntity, bool>> filter = null)
        {
            IQueryable<TEntity> query = filter == null ? _context.Set<TEntity>() : _context.Set<TEntity>().Where(filter);
            return query;
        }

        public async Task<TEntity> Create(TEntity entity)
        {
            try
            {
                _context.Set<TEntity>().Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Delete(TEntity entity)
        {
            try
            {
                _context.Set<TEntity>().Remove(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<TEntity> Get(Expression<Func<TEntity, bool>> filter)
        {
            try { 
                TEntity entity = await _context.Set<TEntity>().FirstOrDefaultAsync(filter);
                return entity;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Update(TEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            var response = await _context.SaveChangesAsync();
            return response > 0;
        }
    }
}
