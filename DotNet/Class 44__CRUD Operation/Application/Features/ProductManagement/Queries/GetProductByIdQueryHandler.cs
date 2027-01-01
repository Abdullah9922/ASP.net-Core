using Application.Contracts;
using Cortex.Mediator.Queries;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.ProductManagement.Queries
{
    public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery,Product>
    {
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;

        public GetProductByIdQueryHandler(IApplicationUnitOfWork applicationUnitOfWork)
        {
            _applicationUnitOfWork = applicationUnitOfWork;
        }

        public async Task<Product?> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            return await _applicationUnitOfWork.ProductRepository.GetByIdAsync(query.Id, cancellationToken);
        }
    }
}
