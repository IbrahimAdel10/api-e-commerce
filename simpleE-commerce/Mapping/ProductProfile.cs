using AutoMapper;
using DataLayer.Entities;
using ServiceLayer.DTOs;

namespace simpleE_commerce.Mapping
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDTO>();

            CreateMap<ProductCreateDTO, Product>();

            CreateMap<ProductUpdateDTO, Product>();
        }
    }
}
