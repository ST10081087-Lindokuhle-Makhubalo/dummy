using Azure.Storage.Files.Shares;
using Microsoft.Extensions.Configuration;

namespace ABC_RETAIL.Services
{
    public class FileService
    {
        private readonly string _connectionString;

        public FileService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AzureStorage");
        }

        public ShareClient GetFileShare(string shareName)
        {
            var shareClient = new ShareClient(_connectionString, shareName);
            shareClient.CreateIfNotExists();
            return shareClient;
        }
    }
}

