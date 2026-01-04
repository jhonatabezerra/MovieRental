
using MovieRental.DTOs.Customer;
using MovieRental.PageConfiguration;

namespace MovieRental.Customer
{
    public interface ICustomerFeature
    {
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<CustomerListItemDto>> GetAllAsync(int page = 1, int pageSize = 10, string orderBy = "name", bool ascending = true, CancellationToken cancellationToken = default);
        Task<CustomerDto?> GetCustomerByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default);
        Task<CustomerDto?> GetCustomerByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<CustomerDto> SaveAsync(string customerName, CancellationToken cancellationToken = default);
        Task<UpdateCustomerRequest?> UpdateAsync(int id, UpdateCustomerRequest customerDto, CancellationToken cancellationToken = default);
    }
}
