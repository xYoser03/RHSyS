using AutoMapper;
using RhSys.Application.DTOs;
using RhSys.Domain.Entities;

namespace RhSys.Application.Mappings;

public class EmpleadoProfile : Profile
{
    public EmpleadoProfile()
    {
        // Mapeo: de Empleado → EmpleadoResponseDto
        // AutoMapper une las propiedades que tienen el mismo nombre automáticamente.
        // EstadoContrato y TipoContrato son enums, pero el DTO los tiene como string,
        // así que le decimos que los convierta usando .ToString()
        CreateMap<Empleado, EmpleadoResponseDto>()
            .ForMember(dest => dest.EstadoContrato,
                       opt => opt.MapFrom(src => src.EstadoContrato.ToString()))
            .ForMember(dest => dest.TipoContrato,
                       opt => opt.MapFrom(src => src.TipoContrato.ToString()));

        // Mapeo: de CrearEmpleadoDto → Empleado (para crear uno nuevo)
        CreateMap<CrearEmpleadoDto, Empleado>();
    }
}
