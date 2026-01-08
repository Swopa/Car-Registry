using CarRegistry.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Operations.Queries
{
    public class GetOperationByIdQuery() : IRequest<OperationDto>
    {
        public int Id { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}
