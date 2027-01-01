using Cortex.Mediator.Queries;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.ProductManagement.Queries
{
    public class GetProductByIdQuery : IQuery<Product>
    {
        public Guid Id { get; set; }
    }
}
