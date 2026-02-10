//using Contracts;
//using MassTransit;

//namespace notifications_api.Consumers
//{
//    public class UserCreatedConsumer : IConsumer<UserCreatedEvent>
//    {
//        private readonly ILogger<UserCreatedConsumer> _logger;
//        public UserCreatedConsumer(ILogger<UserCreatedConsumer> logger) => _logger = logger;
//        public Task Consume(ConsumeContext<UserCreatedEvent> context)
//        {
//            var u = context.Message;
//            _logger.LogInformation("[Notifications] Enviado e-mail de boas-vindas para {Email} (UserId {UserId})", u.Email, u.UserId);
//            return Task.CompletedTask;
//        }
//    }
//}
