using Azure;
using Azure.Data.Tables;
using AzureStorageApi.Models;

namespace AzureStorageApi.Services
{
    public class UserService
    {
        private readonly TableClient _table;

        public UserService(TableServiceClient tableServiceClient)
        {
            _table = tableServiceClient.GetTableClient("Users");

            _table.CreateIfNotExists();
        }

        public async Task<bool> RegisterAsync(
            string login,
            string password)
        {
            var entity = new UserEntity
            {
                RowKey = login,
                Password = password
            };

            try
            {
                await _table.AddEntityAsync(entity);

                return true;
            }
            catch (RequestFailedException)
            {
                return false;
            }
        }

        public async Task<UserEntity?> GetUserAsync(
            string login)
        {
            try
            {
                var response =
                    await _table.GetEntityAsync<UserEntity>(
                        "USERS",
                        login);

                return response.Value;
            }
            catch (RequestFailedException)
            {
                return null;
            }
        }
    }
}