using Azure;
using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;

namespace NbaCardGame.Server.Data.AzureTables;

/// <summary>
/// Wrapper for Azure Table Storage operations
/// </summary>
public class TableStorageClient : ITableStorageClient
{
    private readonly TableServiceClient _serviceClient;
    private readonly ILogger<TableStorageClient> _logger;
    private readonly Dictionary<string, TableClient> _tableClients = new();

    public TableStorageClient(IConfiguration configuration, ILogger<TableStorageClient> logger)
    {
        var connectionString = configuration["Azure:TableStorage:ConnectionString"]
            ?? throw new InvalidOperationException("Azure Table Storage connection string not configured. Key: 'Azure:TableStorage:ConnectionString'");

        _serviceClient = new TableServiceClient(connectionString);
        _logger = logger;

        _logger.LogInformation("TableStorageClient initialized");
    }

    public TableClient GetTableClient(string tableName)
    {
        if (_tableClients.TryGetValue(tableName, out var existingClient))
        {
            return existingClient;
        }

        var tableClient = _serviceClient.GetTableClient(tableName);
        tableClient.CreateIfNotExists();
        _tableClients[tableName] = tableClient;

        _logger.LogInformation("Table client created for table: {TableName}", tableName);
        return tableClient;
    }

    public async Task<Response> UpsertEntityAsync<T>(string tableName, T entity, TableUpdateMode mode = TableUpdateMode.Replace) where T : class, ITableEntity
    {
        var tableClient = GetTableClient(tableName);
        var response = await tableClient.UpsertEntityAsync(entity, mode);
        _logger.LogDebug("Entity upserted to {TableName}: PartitionKey={PartitionKey}, RowKey={RowKey}", 
            tableName, entity.PartitionKey, entity.RowKey);
        return response;
    }

    public async Task<T?> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey) where T : class, ITableEntity, new()
    {
        var tableClient = GetTableClient(tableName);
        try
        {
            var response = await tableClient.GetEntityAsync<T>(partitionKey, rowKey);
            return response.Value;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            _logger.LogDebug("Entity not found in {TableName}: PartitionKey={PartitionKey}, RowKey={RowKey}", 
                tableName, partitionKey, rowKey);
            return null;
        }
    }

    public IAsyncEnumerable<T> QueryEntitiesAsync<T>(string tableName, string? filter = null) where T : class, ITableEntity, new()
    {
        var tableClient = GetTableClient(tableName);
        return tableClient.QueryAsync<T>(filter);
    }

    public async Task<Response> DeleteEntityAsync(string tableName, string partitionKey, string rowKey, ETag etag = default)
    {
        var tableClient = GetTableClient(tableName);
        var response = await tableClient.DeleteEntityAsync(partitionKey, rowKey, etag);
        _logger.LogDebug("Entity deleted from {TableName}: PartitionKey={PartitionKey}, RowKey={RowKey}", 
            tableName, partitionKey, rowKey);
        return response;
    }
}
