using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class DeleteOperationCommand : IRequest
    {
        public int Id { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}
