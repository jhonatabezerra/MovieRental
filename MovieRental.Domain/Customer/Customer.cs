using System.ComponentModel.DataAnnotations;

namespace MovieRental.Domain.Customer;

public class Customer
{
    [Key]
    public int Id { get; set; }

    [Required]
    public required string Name { get; set; }

    public ICollection<Rental.Rental>? Rentals { get; set; }
}
