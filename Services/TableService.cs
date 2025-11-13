using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;


namespace ABC_RETAIL.Services
{
    public class TableService
    {
        private readonly string _connectionString;

        public TableService(IConfiguration configuration)
        {
            // Ensure connection string is not null
            _connectionString = configuration.GetConnectionString("AzureStorage")
                                ?? throw new ArgumentNullException(
                                    "AzureStorage connection string is missing in appsettings.json");
        }

        /// <summary>
        /// Returns a TableClient instance for the specified table.
        /// If the table does not exist, it will be created automatically.
        /// </summary>
        public TableClient GetTableClient(string tableName)
        {
            var serviceClient = new TableServiceClient(_connectionString);
            var tableClient = serviceClient.GetTableClient(tableName);
            tableClient.CreateIfNotExists();
            return tableClient;
        }

        /// <summary>
        /// Async version of GetTableClient for scalable operations.
        /// </summary>
        public async Task<TableClient> GetTableClientAsync(string tableName)
        {
            var serviceClient = new TableServiceClient(_connectionString);
            var tableClient = serviceClient.GetTableClient(tableName);
            await tableClient.CreateIfNotExistsAsync();
            return tableClient;
        }
    }
}
