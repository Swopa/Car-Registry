using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.People.Commands;
using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Features.Technicals.Marks.Commands;
using CarRegistry.Application.Features.Technicals.Models.Commands;
using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //People
            CreateMap<Person, PersonDto>();
            CreateMap<CreatePersonCommand, Person>();
            CreateMap<DeletePersonCommand, Person>();


            //Operations
            CreateMap<Operation, OperationDto>()
                .ForMember(dest => dest.OperationTypeId, opt => opt.MapFrom(src => (int)src.OperationType.Id))
                .ForMember(dest => dest.FuelTypeId, opt => opt.MapFrom(src => (int)src.FuelType.Id))
                .ForMember(dest => dest.SteeringWheelSideId, opt => opt.MapFrom(src => (int)src.SteeringWheelSide.Id));
                
            CreateMap<Operation, OperationGetDto>()
                .ForMember(dest => dest.OperationType, opt => opt.MapFrom(src => src.OperationType.OperationName))
                .ForMember(dest => dest.CarType, opt => opt.MapFrom(src => src.CarType.Type))
                .ForMember(dest => dest.Color, opt => opt.MapFrom(src => src.Color.Type))
                .ForMember(dest => dest.FuelType, opt => opt.MapFrom(src => src.FuelType.Type))
                .ForMember(dest => dest.SteeringWheelSide, opt => opt.MapFrom(src => src.SteeringWheelSide.Type))
                .ForMember(dest => dest.Mark, opt => opt.MapFrom(src => src.Mark.Name))
                .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Model.Name));

            //Car Types
            CreateMap<CarType, CarTypesDto>();
            CreateMap<CreateCarTypesCommand, CarType>();

            //Colors
            CreateMap<Color, ColorDto>();
            CreateMap<CreateColorCommand, Color>();
            CreateMap<UpdateColorCommand, Color>();

            //Marks
            CreateMap<CreateMarkCommand, Mark>();
            CreateMap<Mark, MarkDto>();

            //Models
            CreateMap<CreateModelCommand, Model>();
            CreateMap<Model, ModelDto>();
            
        }
    }
}
