using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.DTOs.Rental;
using MovieRental.Domain.Rental;

namespace MovieRental.Application.Interfaces;

public interface IRentalRepository
{
	Task<RentalResponseDto> SaveAsync(CreateRentalRequest rental, CancellationToken cancellationToken = default);
    Task<IEnumerable<RentalResponseDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<RentalResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateRentalRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<RentalResponseDto>> GetRentalsByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default);
}