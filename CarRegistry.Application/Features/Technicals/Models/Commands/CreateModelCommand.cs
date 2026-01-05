using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Models.Commands
{
    public class CreateModelCommand : IRequest
    {
        public string model {  get; set; }
        public string mark { get; set; }
    }
}
