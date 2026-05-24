using Azure;
using Azure.Data.Tables;

namespace AzureStorageApi.Models
{
    public class SessionEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "SESSIONS";

        public string RowKey { get; set; } = default!;

        public string SessionId { get; set; } = default!;

        public DateTimeOffset? Timestamp { get; set; }

        public ETag ETag { get; set; }
    }
}
