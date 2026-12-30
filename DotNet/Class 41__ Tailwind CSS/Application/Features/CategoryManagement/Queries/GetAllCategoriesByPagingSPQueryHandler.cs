using Application.Contracts;
using Cortex.Mediator.Queries;
using Demo.Application.Contracts;
using Demo.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.CategoryManagement.Queries
{
    public class GetAllCategoriesByPagingSPQueryHandler : IQueryHandler<GetAllCategoriesByPagingSPQuery,
        (IList<CategoryDTO>, int, int, int, int)>
    {
        private readonly IApplicationUnitOfWork _unitOfWork;
        public GetAllCategoriesByPagingSPQueryHandler(IApplicationUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IList<CategoryDTO>, int, int, int, int)> Handle(GetAllCategoriesByPagingSPQuery query, 
            CancellationToken cancellationToken)
        {
            var storedProcName = "GetCategories";

            var output = await _unitOfWork.SqlUtility.QueryWithStoredProcedureAsync<CategoryDTO>(storedProcName, 
                new Dictionary<string, object?>
                {
                    { "Name", query.Name ?? (object?)DBNull.Value },
                    { "IsVisible", query.IsVisible.HasValue ? (object)query.IsVisible.Value : (object?)DBNull.Value },
                    { "OrderBy", query.SortText ?? (object?)DBNull.Value },
                    { "PageIndex", query.PageIndex ?? (object?)DBNull.Value },
                    { "PageSize", query.PageSize ?? (object?)DBNull.Value }
                },
                new Dictionary<string, Type>
                {
                    { "Total", typeof(int) },
                    { "TotalDisplay", typeof(int) },
                    { "VisibleCount", typeof(int) },
                    { "ProductsTotal", typeof(int) }
                });

            return (output.result,
                (int)output.outValues["Total"],
                (int)output.outValues["TotalDisplay"],
                (int)output.outValues["VisibleCount"],
                (int)output.outValues["ProductsTotal"]);
        }
    }
}
