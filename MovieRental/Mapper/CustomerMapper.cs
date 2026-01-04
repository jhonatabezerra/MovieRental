using AutoMapper;
using MovieRental.DTOs.Customer;

namespace MovieRental.Mapper;

public class CustomerMapper : Profile
{
    public CustomerMapper()
    {
        CreateMap<Customer.Customer, CustomerDto>().ReverseMap();
    }
}