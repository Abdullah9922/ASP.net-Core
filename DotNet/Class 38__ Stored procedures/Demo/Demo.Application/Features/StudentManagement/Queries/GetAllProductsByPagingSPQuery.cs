using Cortex.Mediator.Queries;
using Demo.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.StudentManagement.Queries
{
    public class GetAllStudentsByPagingSPQuery : IQuery<(IList<StudentDTO>, int, int)>
    {
        public string? Name { get; set; } = null;
        public int? AgeFrom { get; set; }
        public int? AgeTo { get; set; } 
        public string? SortText { get; set; } = null;
        public int? PageIndex { get; set; } = null;
        public int? PageSize { get; set; } = null;
    }
}
