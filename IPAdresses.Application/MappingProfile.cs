using AutoMapper;
using IPAdresses.API.DTOs;
using IPAdresses.Application.Models;
using System;

namespace IPAdresses.Application
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<IPAddress, InformationDTO>()
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country.Name))
                .ForMember(dest => dest.TwoLetterCode, opt => opt.MapFrom(src => src.Country.TwoLetterCode))
                .ForMember(dest => dest.ThreeLetterCode, opt => opt.MapFrom(src => src.Country.ThreeLetterCode));
        }
    }
}
