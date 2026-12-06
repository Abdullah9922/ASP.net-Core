using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Cortex.Mediator.Commands;
using Application.Contracts;
using System.Reflection.Metadata.Ecma335;

namespace Application.Features.StudentManagement.Commands
{
    public class AddStudentCommandHandler : ICommandHandler<AddStudentCommand, Student>
    {
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;
        public AddStudentCommandHandler(IApplicationUnitOfWork applicationUnitOfWork)
        {
            _applicationUnitOfWork = applicationUnitOfWork;
        }

        public async Task<Student> Handle (AddStudentCommand command, CancellationToken cancellationToken)
        {
            command.Student.Id = Guid.NewGuid();

            await _applicationUnitOfWork.StudentRepository.AddAsync(command.Student, cancellationToken);
            await _applicationUnitOfWork.SaveAsync(cancellationToken);

            return command.Student;
        }
    }
}
