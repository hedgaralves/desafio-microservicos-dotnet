using EstoqueService.Data;
using Infra.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EstoqueService.Messaging
{
    public class EstoqueConsumer : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly string _hostname = "rabbitmq";
        private readonly string _queueName = "venda-realizada";
        private readonly string _username = "guest";
        private readonly string _password = "guest";

        public EstoqueConsumer(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new RabbitMQ.Client.ConnectionFactory()
            {
                HostName = _hostname,
                UserName = _username,
                Password = _password
            };
            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();
            channel.QueueDeclare(queue: _queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new RabbitMQ.Client.Events.EventingBasicConsumer(channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = System.Text.Encoding.UTF8.GetString(body);
                // Aqui você pode desserializar o JSON e atualizar o estoque
                // Exemplo: { "ProdutoId": 1, "Quantidade": 2 }
                try
                {
                    var venda = System.Text.Json.JsonSerializer.Deserialize<VendaMessage>(message);
                    if (venda != null)
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var db = scope.ServiceProvider.GetRequiredService<EstoqueDbContext>();
                        var produto = await db.Produtos.FindAsync(venda.ProdutoId);
                        if (produto != null && produto.Quantidade >= venda.Quantidade)
                        {
                            produto.Quantidade -= venda.Quantidade;
                            await db.SaveChangesAsync();
                        }
                    }
                }
                catch { /* logar erro */ }
            };
            channel.BasicConsume(
                queue: _queueName,
                autoAck: true,
                consumerTag: string.Empty,
                noLocal: false,
                exclusive: false,
                arguments: null,
                consumer: consumer
            );
            return Task.CompletedTask;
        }

        private class VendaMessage
        {
            public int ProdutoId { get; set; }
            public int Quantidade { get; set; }
        }
    }
}
