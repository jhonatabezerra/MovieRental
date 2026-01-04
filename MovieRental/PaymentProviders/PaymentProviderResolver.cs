namespace MovieRental.PaymentProviders
{
    public class PaymentProviderResolver : IPaymentProviderResolver
    {
        private readonly IServiceProvider _serviceProvider;

        public PaymentProviderResolver(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IPaymentProvider Resolve(string paymentMethod)
        {
            return paymentMethod.ToLower() switch
            {
                "mbway" => _serviceProvider.GetRequiredService<MbWayProvider>(),
                "paypal" => _serviceProvider.GetRequiredService<PayPalProvider>(),
                _ => throw new ArgumentException("Invalid payment method")
            };
        }
    }

}
