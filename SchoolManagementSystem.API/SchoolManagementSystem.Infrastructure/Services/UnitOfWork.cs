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
    public class UnitOfWork:IUnitOfWork
    {
        private readonly SchoolAppDbContext _context;
        private readonly ISchoolContext _schoolContext;
        private readonly Dictionary<Type, object> _repositories = new();

        private bool _disposed;

        public UnitOfWork(SchoolAppDbContext context, ISchoolContext schoolContext)
        {
            this._context = context;
            this._schoolContext = schoolContext;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (!_repositories.ContainsKey(type))
            {
                var repoInstance = new RepositoryService<T>(_context,_schoolContext);
                _repositories.Add(type, repoInstance);
            }

            return (IRepository<T>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                _context.Dispose();
            }

            _disposed = true;
        }
    }
}
