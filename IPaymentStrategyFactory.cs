public interface IPaymentStrategyFactory
{
    IPaymentStrategy GetStrategy(string paymentType);
}
