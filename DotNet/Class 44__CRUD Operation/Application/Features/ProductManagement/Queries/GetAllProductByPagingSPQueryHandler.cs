using Application.Contracts;
using Cortex.Mediator.Queries;
using Domain.Contracts;
using Domain.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.ProductManagement.Queries
{
    public class GetAllProductByPagingSPQueryHandler : IQueryHandler<GetAllProductByPagingSPQuery, (IList<ProductDTO>,int,int)>
    {
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;
        public GetAllProductByPagingSPQueryHandler(IApplicationUnitOfWork unitOfWork)
        {
            _applicationUnitOfWork = unitOfWork;
        }

        public async Task<(IList<ProductDTO>, int, int)> Handle(GetAllProductByPagingSPQuery query, CancellationToken cancellationToken)
        {
            var storedProcedureName = "GetProducts";

            var output = await _applicationUnitOfWork.SqlUtility.QueryWithStoredProcedureAsync<ProductDTO>(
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
