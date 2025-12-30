using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.People.Commands;
using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Features.Technicals.Marks;
using CarRegistry.Application.Features.Technicals.Models;
using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Person, PersonDto>();
            CreateMap<CreatePersonCommand, Person>();
            CreateMap<DeletePersonCommand, Person>();
           

            CreateMap<Technical, TechnicalDto>()
                .ForMember(dest => dest.CarTypeName, opt => opt.MapFrom(src => src.CarType.Type))
                .ForMember(dest => dest.ColorName, opt => opt.MapFrom(src => src.CarColor.Type))
                .ForMember(dest => dest.FuelTypeName, opt => opt.MapFrom(src => src.FuelType.Type))
                .ForMember(dest => dest.SteeringWheelSideName, opt => opt.MapFrom(src => src.SteeringWheelSide.Type));

            CreateMap<Operation, OperationDto>()
                .ForMember(dest => dest.OperationType, opt => opt.MapFrom(src => src.OperationType.OperationName))
                .ForMember(dest => dest.CarType, opt => opt.MapFrom(src => src.CarType.Type))
                .ForMember(dest => dest.Color, opt => opt.MapFrom(src => src.Color.Type))
                .ForMember(dest => dest.FuelType, opt => opt.MapFrom(src => src.FuelType.Type))
                .ForMember(dest => dest.SteeringWheelSide, opt => opt.MapFrom(src => src.SteeringWheelSide.Type))
                .ForMember(dest => dest.Mark, opt => opt.MapFrom(src => src.Mark.Name))
                .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Model.Name));

            CreateMap<CreateColorCommand, Color>();
            CreateMap<UpdateColorCommand, Color>();

            CreateMap<CreateCarTypesCommand, CarType>();

            CreateMap<CreateMarkCommand, Mark>();

            CreateMap<CreateModelCommand, Model>();
            
        }
    }
}
