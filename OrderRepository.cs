public class OrderRepository : IOrderRepository
{
    public Order GetOrder(int orderId)
    {
        // Simulated DB call
        return new Order
        {
            Id = orderId,
            PaymentType = orderId % 2 == 0 ? "CreditCard" : "PayPal",
            Amount = 99.99m
        };
    }
}