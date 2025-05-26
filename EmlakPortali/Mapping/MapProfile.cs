using AutoMapper;
using EmlakPortali.DTOs;
using EmlakPortali.Models;

namespace EmlakPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<City, CityDto>().ReverseMap();

            CreateMap<District, DistrictDto>()
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.Name))
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId))
                .ReverseMap()
                    .ForMember(dest => dest.City, opt => opt.Ignore()); // City nesnesini map etme

            CreateMap<Property, PropertyDto>()
                .ForMember(dest => dest.PropertyTypeName, opt => opt.MapFrom(src => src.PropertyType.Name))
                .ForMember(dest => dest.AppUserName, opt => opt.MapFrom(src => src.AppUser.UserName))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District.Name))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images))  // Direkt PropertyImage listesi
                .ReverseMap()
                .ForMember(dest => dest.PropertyType, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.District, opt => opt.Ignore())
                .ForMember(dest => dest.Images, opt => opt.Ignore());

            CreateMap<PropertyImage, PropertyImageDto>().ReverseMap();
            CreateMap<PropertyType, PropertyTypeDto>().ReverseMap();
            CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();
        }
    }
}
