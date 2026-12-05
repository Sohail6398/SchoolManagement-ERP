using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Core.Entities;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Infrastructure.Database;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Services
{
    public class RepositoryService<T> : IRepository<T> where T : class
    {
        protected readonly SchoolAppDbContext _context;
        protected readonly DbSet<T> _dbSet;
        protected readonly ISchoolContext _schoolContext;

        public RepositoryService(SchoolAppDbContext context, ISchoolContext schoolContext)
        {
            this._context = context;
            this._dbSet = _context.Set<T>();
            this._schoolContext = schoolContext;
        }

        /// <summary>
        /// Add a new entity and return the added entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<T> AddAsync(T entity)
        {
            if (entity is ISchoolContext schoolEntity)
            {
                schoolEntity.SchoolId = _schoolContext.SchoolId;
            }
            var result = await _dbSet.AddAsync(entity);
            return result.Entity;
        }

        /// <summary>
        /// Update the entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task UpdateAsync(T entity)
        {
            
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Delete the entity by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task DeleteAsync(Guid id)
        {
            var entityType = _context.Model.FindEntityType(typeof(T));
            var keyProperty = entityType!.FindPrimaryKey()!.Properties.First();
            var entity = await _dbSet.FirstOrDefaultAsync(e =>
            EF.Property<Guid>(e, keyProperty.Name) == id &&
            EF.Property<Guid>(e, "SchoolId") == _schoolContext.SchoolId);
            if (entity == null)
            {
                throw new Exception("Entity not found");
            }
            _dbSet.Remove(entity);
        }


        /// <summary>
        /// Delete a range of entities
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public Task DeleteRangeAsync(IEnumerable<T> entities)
        {
            if (entities == null || !entities.Any())
                return Task.CompletedTask;

            _dbSet.RemoveRange(entities);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Get all entities
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        /// <summary>
        /// Get entity by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<T> GetByIdAsync(Guid id)
        {
            var entityType = _context.Model.FindEntityType(typeof(T));
            var keyProperty = entityType!.FindPrimaryKey()!.Properties.First();
            var entity = await _dbSet.FirstOrDefaultAsync(e =>
            EF.Property<Guid>(e, keyProperty.Name) == id &&
            EF.Property<Guid>(e, "SchoolId") == _schoolContext.SchoolId);
            if (entity == null)
            {
                return null;
            }
            return entity;
        }

        /// <summary>
        /// Query entities
        /// </summary>
        /// <returns></returns>
        public IQueryable<T> Query()
        {
            return _dbSet.AsQueryable();
        }
        
    }
}
