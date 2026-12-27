using Application.Contracts;
using Cortex.Mediator.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.ProductManagement.Commands
{
    public class ProductAddCommandHandler : ICommandHandler<ProductAddCommand, Product>
    {
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;

        public ProductAddCommandHandler(IApplicationUnitOfWork applicationUnitOfWork)
        {
            _applicationUnitOfWork = applicationUnitOfWork;
        }

        public async Task<Product> Handle(ProductAddCommand command , CancellationToken cancellationToken)
        {
            command.Product.Id = Guid.NewGuid();
            await _applicationUnitOfWork.ProductRepository.AddAsync(command.Product, cancellationToken);
            await _applicationUnitOfWork.SaveAsync(cancellationToken);
            return command.Product;
        }
    }
}
