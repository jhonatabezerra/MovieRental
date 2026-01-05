using AutoMapper;
using MovieRental.Application.DTOs.Rental;
using MovieRental.Domain.Rental;

namespace MovieRental.Application.Mapper;

public class RentalMapper : Profile
{
    public RentalMapper()
    {
        CreateMap<Rental, RentalResponseDto>().ReverseMap();
        CreateMap<Rental, CreateRentalRequest>().ReverseMap();
    }
}
