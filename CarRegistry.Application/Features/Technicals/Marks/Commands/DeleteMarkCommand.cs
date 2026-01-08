using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Marks.Commands
{
    public class DeleteMarkCommand : IRequest
    {
        public int Id { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}
