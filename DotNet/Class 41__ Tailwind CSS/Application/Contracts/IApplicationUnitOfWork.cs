using Application.Contracts.Repositories;
using Demo.Application.Contracts;
using Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Contracts
{
    public interface IApplicationUnitOfWork : IUnitOfWork
    {
        IProductRepository ProductRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        ISqlUtility SqlUtility { get; }
    }
}
