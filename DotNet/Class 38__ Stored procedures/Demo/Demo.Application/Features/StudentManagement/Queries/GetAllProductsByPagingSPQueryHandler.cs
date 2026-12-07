using Cortex.Mediator.Queries;
using Demo.Application.Contracts;
using Demo.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.StudentManagement.Queries
{
    public class GetAllStudentsByPagingSPQueryHandler : IQueryHandler<GetAllStudentsByPagingSPQuery, (IList<StudentDTO>, int, int)>
    {
        private readonly IApplicationUnitOfWork _unitOfWork;

        public GetAllStudentsByPagingSPQueryHandler(IApplicationUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IList<StudentDTO>, int, int)> Handle(GetAllStudentsByPagingSPQuery query,
            CancellationToken cancellationToken)
        {
            var storedProcedureName = "GetProducts";

            var output = await _unitOfWork.SqlUtility.QueryWithStoredProcedureAsync<StudentDTO>(
                storedProcedureName,
                new Dictionary<string, object?>
                {
                    { "Name", query.Name ?? (object)DBNull.Value },
                    { "AgeFrom", query.AgeFrom ?? (object)DBNull.Value },
                    { "AgeTo", query.AgeTo ?? (object)DBNull.Value },
                    { "SortText", query.SortText ?? (object)DBNull.Value },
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
