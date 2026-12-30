using Application.Contracts;
using Cortex.Mediator.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.CategoryManagement.Commands
{
    public class CategoryAddCommandHandler : ICommandHandler<CategoryAddCommand, Guid>
    {
        private readonly IApplicationUnitOfWork _unitOfWork;
        public CategoryAddCommandHandler(IApplicationUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(CategoryAddCommand command, CancellationToken cancellationToken)
        {
            var slugExists = await _unitOfWork.CategoryRepository
                .GetCountAsync(c => c.Slug == command.Category.Slug, cancellationToken) > 0;

            if (slugExists)
            {
                throw new InvalidOperationException("A category with the same slug already exists.");
            }

            await _unitOfWork.CategoryRepository.AddAsync(command.Category, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);

            return command.Category.Id;
        }
    }
}
