using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.DTOs.Movie;
using MovieRental.PageConfiguration;

namespace MovieRental.Movie
{
    public class MovieFeatures : IMovieFeatures
    {
        private readonly MovieRentalDbContext _movieRentalDb;

        public MovieFeatures(MovieRentalDbContext movieRentalDb)
        {
            _movieRentalDb = movieRentalDb;
        }

        // TODO: tell us what is wrong in this method? Forget about the async, what other concerns do you have?
        // Awanser: The method does not include any filtering, sorting, or pagination, which could lead to performance issues if the dataset is large.
        // Additionally, it retrieves all columns of the Movie entity, which may not be necessary and could lead to over-fetching of data.
        public async Task<List<Movie>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _movieRentalDb.Movies
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<PagedResult<MovieListItemDto>> GetAllAsync(
            int page = 1,
            int pageSize = 10,
            string orderBy = "title",
            bool ascending = true,
            CancellationToken cancellationToken = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = _movieRentalDb.Movies
                .AsNoTracking();

            // Ordenação controlada (evita SQL injection)
            query = orderBy.ToLower() switch
            {
                "title" => ascending
                    ? query.OrderBy(m => m.Title)
                    : query.OrderByDescending(m => m.Title),
                _ => query.OrderBy(m => m.Id)
            };

            var totalItems = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MovieListItemDto
                {
                    Id = m.Id,
                    Title = m.Title
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<MovieListItemDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                Items = items
            };
        }


        public async Task<Movie?> GetMovieByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _movieRentalDb.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }

        public async Task<Movie> SaveAsync(Movie movie, CancellationToken cancellationToken = default)
        {
            await _movieRentalDb.Movies.AddAsync(movie, cancellationToken);
            await _movieRentalDb.SaveChangesAsync(cancellationToken);
            return movie;
        }

        public async Task<Movie?> UpdateAsync(int id, Movie updatedMovie, CancellationToken cancellationToken = default)
        {
            var movie = await _movieRentalDb.Movies
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

            if (movie == null)
                return null;

            movie.Title = updatedMovie.Title;

            await _movieRentalDb.SaveChangesAsync(cancellationToken);
            return movie;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var movie = await _movieRentalDb.Movies
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

            if (movie == null)
                return false;

            _movieRentalDb.Movies.Remove(movie);
            await _movieRentalDb.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
