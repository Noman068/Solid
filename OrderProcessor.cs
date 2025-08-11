public class OrderProcessor : IOrderProcessor
{
    private readonly IOrderRepository _orderRepository;
    private readonly PaymentService _paymentService;
    private readonly PaymentContext _paymentContext;
    private readonly IPaymentStrategyFactory _paymentStrategyFactory;
    private readonly ILogger _logger;

    public OrderProcessor(IOrderRepository orderRepository,
                          PaymentService paymentService,
                          PaymentContext paymentContext,
                          IPaymentStrategyFactory paymentStrategyFactory,
                          ILogger logger)
    {
        _orderRepository = orderRepository;
        _paymentService = paymentService;
        _paymentContext = paymentContext;
        _paymentStrategyFactory = paymentStrategyFactory;
        _logger = logger;
    }

    public void ProcessOrder(int orderId)
    {
        var order = _orderRepository.GetOrder(orderId);

        try
        {
            var strategy = _paymentStrategyFactory.GetStrategy(order.PaymentType);
            _paymentContext.SetStrategy(strategy);
            _paymentService.ProcessPayment(order.Amount);
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError($"Order {orderId} failed: {ex.Message}");
        }
    }
}
