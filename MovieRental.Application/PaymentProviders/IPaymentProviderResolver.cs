namespace MovieRental.Application.PaymentProviders;

public interface IPaymentProviderResolver
{
    IPaymentProvider Resolve(string paymentMethod);
}
