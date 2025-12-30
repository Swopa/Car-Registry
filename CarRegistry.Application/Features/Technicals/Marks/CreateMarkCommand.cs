using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Marks
{
    public class CreateMarkCommand : IRequest
    {
        public string name { get; set; }
    }
}
