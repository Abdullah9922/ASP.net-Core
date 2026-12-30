using Cortex.Mediator.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.CategoryManagement.Commands
{
    public class CategoryAddCommand : ICommand<Guid>
    {
        public Category Category { get; set; }
    }
}
