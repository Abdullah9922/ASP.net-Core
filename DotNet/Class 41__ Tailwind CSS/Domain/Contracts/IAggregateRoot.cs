using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts
{
    public interface IAggregateRoot<TKey>
    {
        Guid Id { get; }
    }
}
