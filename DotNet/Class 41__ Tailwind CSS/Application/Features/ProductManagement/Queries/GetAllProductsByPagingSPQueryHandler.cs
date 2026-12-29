using Application.Contracts;
using Cortex.Mediator.Queries;
using Demo.Application.Contracts;
using Demo.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.ProductManagement.Queries
{
    public class GetAllProductsByPagingSPQueryHandler : IQueryHandler<GetAllProductsByPagingSPQuery, (IList<ProductDTO>, int, int)>
    {
        private readonly IApplicationUnitOfWork _unitOfWork;

        public GetAllProductsByPagingSPQueryHandler(IApplicationUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IList<ProductDTO>, int, int)> Handle(GetAllProductsByPagingSPQuery query, 
            CancellationToken cancellationToken)
        {
            var storedProcedureName = "GetProducts";

            var output = await _unitOfWork.SqlUtility.QueryWithStoredProcedureAsync<ProductDTO>(
                storedProcedureName, 
                new Dictionary<string, object?>
                {
                    { "Name", query.Name ?? (object)DBNull.Value },
                    { "PriceFrom", query.PriceFrom ?? (object)DBNull.Value },
                    { "PriceTo", query.PriceTo ?? (object)DBNull.Value },
                    { "OrderBy", query.SortText ?? (object)DBNull.Value },
                    { "PageIndex", query.PageIndex ?? (object)DBNull.Value },
                    { "PageSize", query.PageSize ?? (object)DBNull.Value },
                },
                new Dictionary<string, Type>
                {
                    { "Total", typeof(int) },
                    { "TotalDisplay", typeof(int) }
                });

            return (output.result, (int)output.outValues["Total"], (int)output.outValues["TotalDisplay"]);
        }
    }
}
