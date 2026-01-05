namespace MovieRental.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    IMovieRepository Movies { get; }
    IRentalRepository Rentals { get; }

    Task<int> CommitAsync();
}
