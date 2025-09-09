using AutoMapper;
using DataLayer.Entities;
using ServiceLayer.DTOs;

namespace simpleE_commerce.Mapping
{
    public class CartItemProfile : Profile
    {
        public CartItemProfile()
        {
            CreateMap<CartItem, CartItemDTO>().ReverseMap();
            CreateMap<CartItemCreateDTO, CartItem>();
            CreateMap<CartItemUpdateDTO, CartItem>();
        }
    }
}
