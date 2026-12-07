using Cortex.Mediator.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.StudentManagement.Queries
{
    public class GetAllProductsByPagingSPQuery : IQuery<(IList<ProductDTO>, int, int)>
    {
        public string? Name { get; set; } = null;
        public decimal? PriceFrom { get; set; } = null;
        public decimal? PriceTo { get; set; } = null;
        public string? SortText { get; set; } = null;
        public int? PageIndex { get; set; } = null;
        public int? PageSize { get; set; } = null;
    }
}
