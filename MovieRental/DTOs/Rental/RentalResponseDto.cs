using MovieRental.DTOs.Customer;
using MovieRental.DTOs.Movie;

namespace MovieRental.DTOs.Rental;

public class RentalResponseDto
{
    public int Id { get; set; }
    public int DaysRented { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;

    public MovieDto Movie { get; set; } = default!;
    public CustomerDto Customer { get; set; } = default!;
}
