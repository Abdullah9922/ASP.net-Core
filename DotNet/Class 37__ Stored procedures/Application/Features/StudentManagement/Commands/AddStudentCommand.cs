using Domain.Entities;
using Cortex.Mediator.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Application.Features.StudentManagement.Commands
{
    public class AddStudentCommand : ICommand<Student>
    {
        public Student Student { get; set; }
    }
}
