using MovieRental.Application.Interfaces;
using MovieRental.Infrastructure.Context;

namespace MovieRental.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly MovieRentalDbContext _context;

    public UnitOfWork(MovieRentalDbContext context,
                      ICustomerRepository customers,
                      IMovieRepository movies,
                      IRentalRepository rentals)
    {
        _context = context;
        Customers = customers;
        Movies = movies;
        Rentals = rentals;
    }

    public ICustomerRepository Customers { get; }
    public IMovieRepository Movies { get; }
    public IRentalRepository Rentals { get; }

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

