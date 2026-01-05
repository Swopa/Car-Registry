using AutoMapper;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Marks.Commands
{
    public class CreateMarkCommandHandler : IRequestHandler<CreateMarkCommand>
    {
        private readonly IMarkRepository _markRepository;
        private readonly IMapper _mapper;

        public CreateMarkCommandHandler(IMarkRepository markRepository, IMapper mapper)
        {
            _mapper = mapper;
            _markRepository = markRepository;
        }

        public async Task<Unit> Handle(CreateMarkCommand command, CancellationToken cancellationToken) 
        {
            var MarkToCreate = _mapper.Map<Mark>(command);
            MarkToCreate.IsActive = true;
            MarkToCreate.IsDeleted = false;
            await _markRepository.AddAsync(MarkToCreate);
            return Unit.Value;
        }
    }
}
