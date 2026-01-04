using AutoMapper;
using MovieRental.DTOs.Rental;

namespace MovieRental.Mapper;

public class RentalMapper : Profile
{
    public RentalMapper()
    {
        CreateMap<Rental.Rental, RentalResponseDto>().ReverseMap();
    }
}
