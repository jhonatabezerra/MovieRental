using MovieRental.Application.PageConfiguration;
using MovieRental.Domain.Movie;

namespace MovieRental.Application.Interfaces;

public interface IMovieRepository
{
    Task<Movie> SaveAsync(Movie movie, CancellationToken cancellationToken = default);
    Task<Movie?> GetMovieByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Movie>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Movie?> UpdateAsync(int id, Movie updatedMovie, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResult<Movie>> GetAllAsync(int page = 1, int pageSize = 10, string orderBy = "title", bool ascending = true, CancellationToken cancellationToken = default);
}