using Application.Contracts;
using Cortex.Mediator.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Application.Features.StudentManagement.Commands
{
    public class StudentAddCommandHandler : ICommandHandler<StudentAddCommand, Student>
    {
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;
        public StudentAddCommandHandler(IApplicationUnitOfWork applicationUnitOfWork)
        {
            _applicationUnitOfWork = applicationUnitOfWork;
        }

        public async Task<Student> Handle(StudentAddCommand command, CancellationToken cancellationToken)
        {
            command.Student.Id = Guid.NewGuid();
            await _applicationUnitOfWork.StudentRepository.AddAsync(command.Student, cancellationToken);
            await _applicationUnitOfWork.SaveAsync(cancellationToken);
            return command.Student;
        }
    }
}
