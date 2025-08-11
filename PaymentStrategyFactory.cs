public class PaymentStrategyFactory : IPaymentStrategyFactory
{
    private readonly Dictionary<string, IPaymentStrategy> _strategies;

    public PaymentStrategyFactory()
    {
        _strategies = new Dictionary<string, IPaymentStrategy>(StringComparer.OrdinalIgnoreCase)
        {
            { "CreditCard", new CreditCardPaymentStrategy() },
            { "PayPal", new PayPalPaymentStrategy() }
        };
    }

    public IPaymentStrategy GetStrategy(string paymentType)
    {
        if (_strategies.TryGetValue(paymentType, out var strategy))
        {
            return strategy;
        }
        throw new NotSupportedException($"Payment type '{paymentType}' not supported.");
    }
}
