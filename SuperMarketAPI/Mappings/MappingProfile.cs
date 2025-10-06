using AutoMapper;
using SuperMarketAPI.DTOs;
using SuperMarketAPI.Models;

namespace SuperMarketAPI.Mappings
{
    public class MappingProfile: Profile
    {
        public MappingProfile(){

            //Pasar Modelo a DTO
            CreateMap<Product, ProductResponse>();
            CreateMap<User, UserResponse>();

            //Pasar DTO a Modelo
            CreateMap<ProductRequest, Product>();
            CreateMap<UserRequest, User>();
        }
    }
}
