using Cortex.Mediator.Queries;
using Demo.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.CategoryManagement.Queries
{
    public class GetAllCategoriesByPagingSPQuery : IQuery<(IList<CategoryDTO>, int, int, int, int)>
    {
        public string? Name { get; set; } = null;
        public bool? IsVisible { get; set; } = null;
        public string? SortText { get; set; } = "Name asc";
        public int? PageIndex { get; set; } = null;
        public int? PageSize { get; set; } = null;
    }
}
