using System.ComponentModel.DataAnnotations;

namespace MovieRental.DTOs
{
    public class RentMovieRequest
    {
        public int MovieId { get; set; }
        public int CustomerId { get; set; }
        public int Days { get; set; }

        [Required]
        public required string PaymentMethod { get; set; }
    }
}
