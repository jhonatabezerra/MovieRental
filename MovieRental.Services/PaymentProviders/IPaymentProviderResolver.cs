namespace MovieRental.Services.PaymentProviders;

public interface IPaymentProviderResolver
{
    IPaymentProvider Resolve(string paymentMethod);
}
