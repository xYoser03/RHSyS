using AutoMapper;
using RhSys.Application.DTOs;
using RhSys.Domain.Entities;

namespace RhSys.Application.Mappings;

public class NominaProfile : Profile
{
    public NominaProfile()
    {
        CreateMap<Nomina, NominaResponseDto>();
    }
}