using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.DTOs.Movie;

namespace MovieRental.Application.DTOs.Rental;

public class RentalResponseDto
{
    public int Id { get; set; }
    public int DaysRented { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;

    public MovieDto Movie { get; set; } = default!;
    public CustomerDto Customer { get; set; } = default!;
}
