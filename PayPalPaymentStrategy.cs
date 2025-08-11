public class PayPalPaymentStrategy : IPaymentStrategy
{
    public bool Pay(decimal amount)
    {
        Console.WriteLine($"Processing PayPal payment: ${amount}");
        return true;
    }
}
