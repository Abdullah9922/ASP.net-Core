using Cortex.Mediator.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Application.Features.ProductManagement.Commands
{
    public class ProductAddCommand : ICommand<Product>
    {
        public Product Product { get; set; }
    }
}
