using Dapper;
using DotNet.Testcontainers.Builders;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using Gabriels.CRM.Infrastructure.Data.Repositories;
using Gabriels.CRM.Shared.Options;
using Mapster;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Testcontainers.MsSql;

namespace Gabriels.CRM.Integration.Tests.Infrastructure;

public sealed class ContactRepositoryTests : IAsyncLifetime
{
    private MsSqlContainer? _sqlContainer;
    private IContactRepository _repository = null!;
    private string? _skipReason;

    public async Task InitializeAsync()
    {
        try
        {
            _sqlContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
            await _sqlContainer.StartAsync();
            await SeedSchemaAsync();

            var opts = Options.Create(new CrmOptions { SqlTimeout = 30 });
            var factory = new TestDbConnectionFactory(_sqlContainer.GetConnectionString());
            var mapper = new Mapper(new TypeAdapterConfig());

            _repository = new ContactRepository(factory, opts, mapper);
        }
        catch (DockerUnavailableException ex)
        {
            _skipReason = $"Docker unavailable: {ex.Message}";
        }
    }

    public async Task DisposeAsync()
    {
        if (_sqlContainer is not null)
            await _sqlContainer.DisposeAsync();
    }

    [SkippableFact]
    public async Task CreateAsync_ThenGetByIdAsync_ReturnsContact()
    {
        Skip.If(_skipReason is not null, _skipReason);

        var contact = new Contact
        {
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "Integration",
            LastName = "Test",
            Email = "integration@test.com",
            Source = "Test",
            Status = "Active",
            CreatedAt = DateTime.UtcNow
        };

        var id = await _repository.CreateAsync(contact);
        var retrieved = await _repository.GetByIdAsync(id);

        retrieved.Should().NotBeNull();
        retrieved!.FirstName.Should().Be("Integration");
        retrieved.LastName.Should().Be("Test");
        retrieved.Email.Should().Be("integration@test.com");
        retrieved.IdWebsite.Should().Be(1);
    }

    [SkippableFact]
    public async Task DeleteAsync_RemovesContact()
    {
        Skip.If(_skipReason is not null, _skipReason);

        var contact = new Contact
        {
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "ToDelete",
            LastName = "Contact",
            CreatedAt = DateTime.UtcNow
        };

        var id = await _repository.CreateAsync(contact);
        await _repository.DeleteAsync(id);
        var deleted = await _repository.GetByIdAsync(id);

        deleted.Should().BeNull();
    }

    private async Task SeedSchemaAsync()
    {
        await using var conn = new SqlConnection(_sqlContainer!.GetConnectionString());
        await conn.OpenAsync();

        await conn.ExecuteAsync("""
            CREATE TABLE Contacts (
                IdContact     INT IDENTITY(1,1) PRIMARY KEY,
                IdWebsite     INT NOT NULL DEFAULT 1,
                IdContext     INT NOT NULL DEFAULT 1,
                FirstName     NVARCHAR(100) NOT NULL,
                LastName      NVARCHAR(100) NOT NULL,
                Email         NVARCHAR(255) NULL,
                Phone         NVARCHAR(50)  NULL,
                MobilePhone   NVARCHAR(50)  NULL,
                Address       NVARCHAR(500) NULL,
                City          NVARCHAR(100) NULL,
                State         NVARCHAR(100) NULL,
                Zip           NVARCHAR(20)  NULL,
                Country       NVARCHAR(100) NULL,
                IdAgent       INT           NULL,
                Source        NVARCHAR(100) NULL,
                Status        NVARCHAR(50)  NULL,
                Type          NVARCHAR(50)  NULL,
                Notes         NVARCHAR(MAX) NULL,
                IsDeleted     BIT NOT NULL DEFAULT 0,
                CreatedAt     DATETIME NOT NULL DEFAULT GETUTCDATE(),
                UpdatedAt     DATETIME NULL
            );

            CREATE PROCEDURE usp_CRM_GetContactById @IdContact INT AS
                SELECT * FROM Contacts WHERE IdContact = @IdContact AND IsDeleted = 0;

            CREATE PROCEDURE usp_CRM_CreateContact
                @IdWebsite INT, @IdContext INT,
                @FirstName NVARCHAR(100), @LastName NVARCHAR(100),
                @Email NVARCHAR(255) = NULL, @Phone NVARCHAR(50) = NULL,
                @MobilePhone NVARCHAR(50) = NULL, @Address NVARCHAR(500) = NULL,
                @City NVARCHAR(100) = NULL, @State NVARCHAR(100) = NULL,
                @Zip NVARCHAR(20) = NULL, @IdAgent INT = NULL,
                @Source NVARCHAR(100) = NULL, @Status NVARCHAR(50) = NULL,
                @Type NVARCHAR(50) = NULL
            AS
                INSERT INTO Contacts (IdWebsite, IdContext, FirstName, LastName, Email, Phone,
                    MobilePhone, Address, City, State, Zip, IdAgent, Source, Status, Type)
                VALUES (@IdWebsite, @IdContext, @FirstName, @LastName, @Email, @Phone,
                    @MobilePhone, @Address, @City, @State, @Zip, @IdAgent, @Source, @Status, @Type);
                SELECT SCOPE_IDENTITY();

            CREATE PROCEDURE usp_CRM_DeleteContact @IdContact INT AS
                UPDATE Contacts SET IsDeleted = 1 WHERE IdContact = @IdContact;
            """);
    }

    private sealed class TestDbConnectionFactory(string connectionString) : IDbConnectionFactory
    {
        public System.Data.IDbConnection CreateCrmConnection() =>
            new SqlConnection(connectionString);

        public System.Data.IDbConnection CreateListingsConnection() =>
            new SqlConnection(connectionString);

        public System.Data.IDbConnection CreateListingAlertConnection() =>
            new SqlConnection(connectionString);
    }
}
