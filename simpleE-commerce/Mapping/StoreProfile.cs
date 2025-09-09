using AutoMapper;
using DataLayer.Entities;
using ServiceLayer.DTOs;

namespace simpleE_commerce.Mapping
{
    public class StoreProfile : Profile
    {
        public StoreProfile()
        {
            CreateMap<Store, StoreDTO>().ReverseMap();
            CreateMap<StoreCreateDTO, Store>();
            CreateMap<StoreUpdateDTO, Store>();
        }
    }
}
