using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MovieRental.Rental
{
	public class Rental
	{
		[Key]
		public int Id { get; set; }
		public int DaysRented { get; set; }

		public int MovieId { get; set; }

        public Movie.Movie? Movie { get; set; }

        // TODO: we should have a table for the customers
        //public string CustomerName { get; set; }
        public int CustomerId { get; set; }

        public Customer.Customer? Customer { get; set; }

        public string? PaymentMethod { get; set; }

    }
}
