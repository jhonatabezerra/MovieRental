namespace MovieRental.Services.PaymentProviders;

public interface IPaymentProvider
{
    Task<bool> Pay(double price);
}
