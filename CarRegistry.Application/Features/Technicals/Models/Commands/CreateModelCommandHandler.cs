using AutoMapper;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Models.Commands
{
    public class CreateModelCommandHandler : IRequestHandler<CreateModelCommand>
    {
        private readonly IModelRepository _modelRepository;
        private readonly IMarkRepository _markRepository;
        private readonly IMapper _mapper;

        public CreateModelCommandHandler(IModelRepository modelRepository, IMapper mapper, IMarkRepository markRepository)
        {
            _mapper = mapper;
            _modelRepository = modelRepository;
            _markRepository = markRepository;
        }

        public async Task<Unit> Handle(CreateModelCommand command, CancellationToken cancellationToken) 
        {
            
            var Mark = await _markRepository.FindByNameAsync(command.mark);
            if (Mark == null) 
            {
                Mark = new Mark { Name = command.mark, IsActive = true, IsDeleted = false };
            }

            var ModelToCreate = new Model { Name = command.model, MarkId = Mark.Id, IsActive = true, IsDeleted = false};

            ModelToCreate.Mark = Mark;
            await _modelRepository.AddAsync(ModelToCreate);
            return Unit.Value;
        }
    }
}
