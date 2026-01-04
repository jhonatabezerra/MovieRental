using AutoMapper;
using MovieRental.DTOs.Movie;

namespace MovieRental.Mapper;

public class MovieMapper : Profile
{
    public MovieMapper()
    {
        CreateMap<Movie.Movie, MovieDto>().ReverseMap();
    }
}
