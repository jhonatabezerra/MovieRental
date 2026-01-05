namespace MovieRental.Application.DTOs.Customer;

public record struct UpdateRentalRequest(int DaysRented, int MovieId, int CustomerId, string PaymentMethod);
