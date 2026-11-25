using Application.Contracts;
using Cortex.Mediator.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Application.Features.StudentManagement.Quries
{
    public class GetStudentByIdHandler : ICommandHandler<GetStudentById, Student?>
    {
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;
        public GetStudentByIdHandler(IApplicationUnitOfWork applicationUnitOfWork)
        {
            _applicationUnitOfWork = applicationUnitOfWork;
        }

        public async Task<Student?> Handle(GetStudentById command, CancellationToken cancellationToken)
        {
            return await _applicationUnitOfWork.StudentRepository.GetByIdAsync(command.Id, cancellationToken);
        }
    }
}
