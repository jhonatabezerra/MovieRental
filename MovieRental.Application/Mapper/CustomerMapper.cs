using AutoMapper;
using MovieRental.Application.DTOs.Customer;

namespace MovieRental.Application.Mapper;

public class CustomerMapper : Profile
{
    public CustomerMapper()
    {
        CreateMap<Domain.Customer.Customer, CustomerDto>().ReverseMap();
    }
}