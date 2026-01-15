using Azure;
using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NbaCardGame.Server.Data.AzureTables;
using Xunit;

namespace NbaCardGame.Tests.Data.AzureTables;

public class TableStorageClientTests
{
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<TableStorageClient>> _mockLogger;

    public TableStorageClientTests()
    {
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<TableStorageClient>>();
    }

    [Fact]
    public void Constructor_ShouldThrowException_WhenConnectionStringIsNull()
    {
        // Arrange
        _mockConfiguration.Setup(c => c["Azure:TableStorage:ConnectionString"]).Returns((string?)null);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            new TableStorageClient(_mockConfiguration.Object, _mockLogger.Object));
        
        Assert.Contains("Azure:TableStorage:ConnectionString", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldNotThrow_WhenConnectionStringIsValid()
    {
        // Arrange
        var connectionString = "UseDevelopmentStorage=true";
        _mockConfiguration.Setup(c => c["Azure:TableStorage:ConnectionString"]).Returns(connectionString);

        // Act & Assert
        var exception = Record.Exception(() => 
            new TableStorageClient(_mockConfiguration.Object, _mockLogger.Object));
        
        Assert.Null(exception);
    }
}
