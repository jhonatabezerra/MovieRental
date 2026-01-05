namespace MovieRental.Application.PaymentProviders;

public interface IPaymentProvider
{
    Task<bool> Pay(double price);
}
