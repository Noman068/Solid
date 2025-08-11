public class CreditCardPaymentStrategy : IPaymentStrategy
{
    public bool Pay(decimal amount)
    {
        Console.WriteLine($"Processing credit card payment: ${amount}");
        return true;
    }
}
