namespace MovieRental.DTOs
{
    public class CreateRentalRequest
    {
        public int MovieId { get; set; }
        public int CustomerId { get; set; }
        public int DaysRented { get; set; }
        public string? PaymentMethod { get; set; }
    }

}
