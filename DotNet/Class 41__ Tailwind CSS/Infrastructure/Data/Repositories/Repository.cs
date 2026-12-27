using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data.Repositories
{
    public abstract class Repository<IAggregateRoot, TKey> : IRepository<IAggregateRoot, TKey>, IDisposable
        where IAggregateRoot : class, IAggregateRoot<TKey>
        where TKey : IComparable<TKey>
    {
        private readonly DbContext _dbContext;
        private readonly DbSet<IAggregateRoot> _dbSet;

        public Repository(DbContext context)
        {
            _dbContext = context;
            _dbSet = _dbContext.Set<IAggregateRoot>();
        }

        public void Add(IAggregateRoot aggregateRoot)
        {
            _dbSet.Add(aggregateRoot);
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }

        public void Remove(IAggregateRoot aggregateRoot)
        {
            _dbSet.Remove(aggregateRoot);
        }

        public void Update(IAggregateRoot aggregateRoot)
        {
            _dbSet.Update(aggregateRoot);
        }
    }
}
