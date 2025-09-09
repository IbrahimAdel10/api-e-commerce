using AutoMapper;
using DataLayer.Entities;
using ServiceLayer.DTOs;

namespace simpleE_commerce.Mapping
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<CustomerCreateDTO, Customer>();
            CreateMap<Customer, CustomerDTO>();
        }
    }
}
