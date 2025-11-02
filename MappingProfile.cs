using AutoMapper;
using Lesson16.DTOs;
using Lesson16.Models;

namespace Lesson16
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();

            CreateMap<Address, AddressDto>();
            CreateMap<User, UserDto>();

            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Roles,
                    opt => opt.MapFrom(src => src.Roles
                        .Where(r => r.Name != "Guest")
                        .Select(r => r.Name).ToList()));

            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.TotalItems,
                    opt => opt.MapFrom(src => src.Items.Sum(i => i.Quantity)))
                .ForMember(dest => dest.ProductNames,
                    opt => opt.MapFrom(src => src.Items.Select(i => i.ProductName).ToList()));
        }
    }
}
