using MovieRental.DTOs.Customer;
using MovieRental.DTOs.Rental;

namespace MovieRental.Rental;

public interface IRentalFeatures
{
	Task<Rental> SaveAsync(Rental rental, CancellationToken cancellationToken = default);
    Task<IEnumerable<Rental>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Rental?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateRentalRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<RentalResponseDto>> GetRentalsByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default);
}