using Azure;
using Azure.Data.Tables;

namespace AzureStorageApi.Models
{
    public class UserEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "USERS";

        public string RowKey { get; set; } = default!;

        public string Password { get; set; } = default!;

        public DateTimeOffset? Timestamp { get; set; }

        public ETag ETag { get; set; }
    }
}