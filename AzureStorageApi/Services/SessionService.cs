using Azure;
using Azure.Data.Tables;
using AzureStorageApi.Models;

namespace AzureStorageApi.Services
{
    public class SessionService
    {
        private readonly TableClient _table;

        public SessionService(TableServiceClient tableServiceClient)
        {
            _table = tableServiceClient.GetTableClient("Sessions");

            _table.CreateIfNotExists();
        }

        public async Task<string> CreateSessionAsync(
            string login)
        {
            string sessionId =
                Guid.NewGuid().ToString();

            var entity = new SessionEntity
            {
                RowKey = login,
                SessionId = sessionId
            };

            await _table.UpsertEntityAsync(entity);

            return sessionId;
        }

        public async Task<bool> ValidateSessionAsync(
            string login,
            string sessionId)
        {
            try
            {
                var response =
                    await _table.GetEntityAsync<SessionEntity>(
                        "SESSIONS",
                        login);

                return response.Value.SessionId == sessionId;
            }
            catch (RequestFailedException)
            {
                return false;
            }
        }

        public async Task<bool> LogoutAsync(
            string login)
        {
            try
            {
                await _table.DeleteEntityAsync(
                    "SESSIONS",
                    login);

                return true;
            }
            catch (RequestFailedException)
            {
                return false;
            }
        }
    }
}