using AutoMapper;
using MovieRental.Application.DTOs.Movie;
using MovieRental.Domain.Movie;

namespace MovieRental.Application.Mapper;

public class MovieMapper : Profile
{
    public MovieMapper()
    {
        CreateMap<Movie, MovieDto>().ReverseMap();
    }
}
