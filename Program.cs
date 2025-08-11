

class Program
{
    static void Main(string[] args)
    {
        // --- Setup Dependencies ---
        IOrderRepository orderRepository = new OrderRepository();
        ILogger logger = Logger.Instance; // Singleton
        var paymentContext = new PaymentContext();
        var paymentService = new PaymentService(paymentContext, logger);
        IPaymentStrategyFactory paymentStrategyFactory = new PaymentStrategyFactory();

        // --- Create OrderProcessor via interface ---
        IOrderProcessor orderProcessor = new OrderProcessor(
        orderRepository,
        paymentService,
        paymentContext,
        paymentStrategyFactory,
        logger
);
         
         try{
         
        // --- Process Example Orders ---
        Console.WriteLine("\n");
        orderProcessor.ProcessOrder(1); // Should use PayPal
        Console.WriteLine("\n\n");
        orderProcessor.ProcessOrder(2); // Should use CreditCard
            Console.WriteLine("\n");}
            catch (Exception ex)
        {
            logger.LogError($"An error occurred: {ex.Message}");
        }
    }
}
