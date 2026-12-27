using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts
{
    public interface IRepository<IAggregateRoot, TKey>
        where IAggregateRoot : class, IAggregateRoot<TKey>
        where TKey : IComparable<TKey>
    {
        void Add(IAggregateRoot aggregateRoot);
        void Update(IAggregateRoot aggregateRoot);
        void Remove(IAggregateRoot aggregateRoot);
    }
}
