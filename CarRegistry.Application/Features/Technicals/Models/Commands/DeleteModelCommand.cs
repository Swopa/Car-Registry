using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Models.Commands
{
    public class DeleteModelCommand : IRequest
    {
        public int Id { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}
