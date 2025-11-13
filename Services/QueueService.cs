using Azure.Storage.Queues;

namespace ABC_RETAIL.Services
{
    public class QueueService
    {
        private readonly string _connectionString;

        public QueueService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AzureStorage");
        }

        public QueueClient GetQueue(string queueName)
        {
            var queueClient = new QueueClient(_connectionString, queueName);
            queueClient.CreateIfNotExists();
            return queueClient;
        }

        public async Task SendMessageAsync(string queueName, string message)
        {
            var queue = GetQueue(queueName);
            await queue.SendMessageAsync(message);
        }
    }
}


