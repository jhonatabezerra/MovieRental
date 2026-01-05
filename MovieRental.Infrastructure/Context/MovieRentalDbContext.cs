using Microsoft.EntityFrameworkCore;
using MovieRental.Domain.Customer;
using MovieRental.Domain.Movie;
using MovieRental.Domain.Rental;

namespace MovieRental.Infrastructure.Context;

public class MovieRentalDbContext : DbContext
{
    public MovieRentalDbContext(DbContextOptions<MovieRentalDbContext> options)
        : base(options)
    {

    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<Customer> Customers => Set<Customer>();
}