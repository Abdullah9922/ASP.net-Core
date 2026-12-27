using Application.Contracts;
using Cortex.Mediator.Commands;
using Cortex.Mediator.Queries;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.ProductManagement.Queries
{
    public class GetProductByIdQureyHandler : IQueryHandler<GetProductByIdQurey, Product?>
    {
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;
        public GetProductByIdQureyHandler(IApplicationUnitOfWork applicationUnitOfWork)
        {
            _applicationUnitOfWork = applicationUnitOfWork;
        }

        public  Task<Product?> Handle(GetProductByIdQurey command, CancellationToken cancellationToken)
        {
            return  _applicationUnitOfWork.ProductRepository.GetByIdAsync(command.Id, cancellationToken);
        }

        
    }
}
