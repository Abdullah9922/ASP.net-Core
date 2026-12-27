using Cortex.Mediator.Commands;
using Cortex.Mediator.Queries;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Application.Features.ProductManagement.Queries
{
    public class GetProductByIdQurey : IQuery<Product?>
    {
        public Guid Id { get; set; }
    }
}
