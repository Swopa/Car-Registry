using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Colors.Commands
{
    public class DeleteColorCommand : IRequest
    {
        public int Id { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}
