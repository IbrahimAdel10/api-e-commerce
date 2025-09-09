using AutoMapper;
using DataLayer.Entities;
using ServiceLayer.DTOs;

namespace simpleE_commerce.Mapping
{
    public class StoreProductProfile : Profile
    {
        public StoreProductProfile()
        {
            CreateMap<StoreProduct, StoreProductDTO>().ReverseMap();
            CreateMap<StoreProductCreateDTO, StoreProduct>();
            CreateMap<StoreProductUpdateDTO, StoreProduct>();
            CreateMap<StoreProduct, ProductWithStoreInfoDTO>()
     .ForMember(dest => dest.StoreProductId, opt => opt.MapFrom(src => src.StoreProductId))
     .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
     .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
     .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Product.Description))
     .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Product.ImageUrl))
     .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
     .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.Stock));


        }
    }
}
