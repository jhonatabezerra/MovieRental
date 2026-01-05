using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MovieRental.Infrastructure.Context;

namespace MovieRental.Infrastructure.Factories;

public class MovieRentalDbContextFactory
    : IDesignTimeDbContextFactory<MovieRentalDbContext>
{
    public MovieRentalDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MovieRentalDbContext>()
            .UseSqlite("Data Source=movierental.db")
            .Options;

        return new MovieRentalDbContext(options);
    }
}
