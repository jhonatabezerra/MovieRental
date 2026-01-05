using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.PageConfiguration;
using MovieRental.Domain.Customer;

namespace MovieRental.Application.Interfaces;

public interface ICustomerRepository
{
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResult<Customer>> GetAllAsync(int page = 1, int pageSize = 10, string orderBy = "name", bool ascending = true, CancellationToken cancellationToken = default);
    Task<Customer?> GetCustomerByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default);
    Task<Customer?> GetCustomerByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Customer> SaveAsync(string customerName, CancellationToken cancellationToken = default);
    Task<UpdateCustomerRequest?> UpdateAsync(int id, UpdateCustomerRequest customerDto, CancellationToken cancellationToken = default);
}
