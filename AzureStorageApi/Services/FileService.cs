using Azure.Storage.Blobs;
using System.Text;

namespace AzureStorageApi.Services
{
    public class FileService
    {
        private readonly BlobContainerClient _container;

        public FileService(
            BlobServiceClient blobServiceClient)
        {
            _container =
                blobServiceClient.GetBlobContainerClient(
                    "files");

            _container.CreateIfNotExists();
        }

        public async Task UploadAsync(
            string fileName,
            string content)
        {
            var blob =
                _container.GetBlobClient(fileName);

            byte[] bytes =
                Encoding.UTF8.GetBytes(content);

            using var stream =
                new MemoryStream(bytes);

            await blob.UploadAsync(
                stream,
                overwrite: true);
        }

        public async Task<string?> DownloadAsync(
            string fileName)
        {
            try
            {
                var blob =
                    _container.GetBlobClient(fileName);

                var response =
                    await blob.DownloadContentAsync();

                return response.Value.Content.ToString();
            }
            catch
            {
                return null;
            }
        }
    }
}