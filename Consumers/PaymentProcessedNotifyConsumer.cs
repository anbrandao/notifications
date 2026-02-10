//using Contracts;
//using MassTransit;

//namespace notifications_api.Consumers
//{
//    public class PaymentProcessedNotifyConsumer : IConsumer<PaymentProcessedEvent>
//    {
//        private readonly ILogger<PaymentProcessedNotifyConsumer> _logger;
//        public PaymentProcessedNotifyConsumer(ILogger<PaymentProcessedNotifyConsumer> logger) => _logger = logger;
//        public Task Consume(ConsumeContext<PaymentProcessedEvent> context)
//        {
//            var m = context.Message;
//            if (m.Status == PaymentStatus.Approved)
//                _logger.LogInformation("[Notifications] E-mail de confirmação de compra enviado para UserId {UserId}", m.UserId);
//            else
//                _logger.LogInformation("[Notifications] Pagamento rejeitado para Order {OrderId}", m.OrderId);
//            return Task.CompletedTask;
//        }
//    }
//}
