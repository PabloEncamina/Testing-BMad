using Azure;
using Azure.Data.Tables;

namespace NbaCardGame.Server.Data.AzureTables;

/// <summary>
/// Interface for Azure Table Storage operations
/// </summary>
public interface ITableStorageClient
{
    /// <summary>
    /// Gets or creates a table client for the specified table name
    /// </summary>
    TableClient GetTableClient(string tableName);

    /// <summary>
    /// Upserts an entity to the specified table
    /// </summary>
    Task<Response> UpsertEntityAsync<T>(string tableName, T entity, TableUpdateMode mode = TableUpdateMode.Replace) where T : class, ITableEntity;

    /// <summary>
    /// Gets an entity from the specified table
    /// </summary>
    Task<T?> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey) where T : class, ITableEntity, new();

    /// <summary>
    /// Queries entities from the specified table
    /// </summary>
    IAsyncEnumerable<T> QueryEntitiesAsync<T>(string tableName, string? filter = null) where T : class, ITableEntity, new();

    /// <summary>
    /// Deletes an entity from the specified table
    /// </summary>
    Task<Response> DeleteEntityAsync(string tableName, string partitionKey, string rowKey, ETag etag = default);
}
