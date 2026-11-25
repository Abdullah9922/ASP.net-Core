using Cortex.Mediator.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Application.Features.StudentManagement.Quries
{
    public class GetStudentById : ICommand<Student?>
    {
        public Guid Id { get; set; }
    }
}
