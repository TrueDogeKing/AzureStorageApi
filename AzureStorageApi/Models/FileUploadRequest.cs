namespace AzureStorageApi.Models
{
    public class FileUploadRequest
    {
        public string Login { get; set; } = default!;

        public string SessionId { get; set; } = default!;

        public string FileName { get; set; } = default!;

        public string Content { get; set; } = default!;
    }
}