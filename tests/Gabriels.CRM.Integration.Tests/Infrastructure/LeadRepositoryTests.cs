using Dapper;
using DotNet.Testcontainers.Builders;
using Gabriels.CRM.Domain.Entities.Leads;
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

public sealed class LeadRepositoryTests : IAsyncLifetime
{
    private MsSqlContainer? _sqlContainer;
    private ILeadRepository _repository = null!;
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

            _repository = new LeadRepository(factory, opts, mapper);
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
    public async Task CreateAsync_ThenGetByIdAsync_ReturnsLead()
    {
        Skip.If(_skipReason is not null, _skipReason);

        var lead = new Lead
        {
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "Integration",
            LastName = "Lead",
            Email = "lead@test.com",
            Source = "Web",
            Status = "New",
            Budget = 500_000m,
            PropertyType = "SingleFamily",
            CreatedAt = DateTime.UtcNow
        };

        var id = await _repository.CreateAsync(lead);
        var retrieved = await _repository.GetByIdAsync(id);

        retrieved.Should().NotBeNull();
        retrieved!.FirstName.Should().Be("Integration");
        retrieved.LastName.Should().Be("Lead");
        retrieved.Email.Should().Be("lead@test.com");
        retrieved.Budget.Should().Be(500_000m);
        retrieved.PropertyType.Should().Be("SingleFamily");
        retrieved.IdWebsite.Should().Be(1);
    }

    [SkippableFact]
    public async Task UpdateAsync_PersistsChanges()
    {
        Skip.If(_skipReason is not null, _skipReason);

        var lead = new Lead
        {
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "Before",
            LastName = "Update",
            CreatedAt = DateTime.UtcNow
        };

        var id = await _repository.CreateAsync(lead);
        var created = await _repository.GetByIdAsync(id);

        var updated = new Lead
        {
            IdLead = id,
            IdWebsite = created!.IdWebsite,
            IdContext = created.IdContext,
            FirstName = created.FirstName,
            LastName = created.LastName,
            Status = "Qualified",
            Budget = 750_000m,
            PropertyType = "Condo",
            CreatedAt = created.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        };

        await _repository.UpdateAsync(updated);
        var retrieved = await _repository.GetByIdAsync(id);

        retrieved!.Status.Should().Be("Qualified");
        retrieved.Budget.Should().Be(750_000m);
        retrieved.PropertyType.Should().Be("Condo");
    }

    [SkippableFact]
    public async Task DeleteAsync_SoftDeletesLead()
    {
        Skip.If(_skipReason is not null, _skipReason);

        var lead = new Lead
        {
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "ToDelete",
            LastName = "Lead",
            CreatedAt = DateTime.UtcNow
        };

        var id = await _repository.CreateAsync(lead);
        await _repository.DeleteAsync(id);
        var deleted = await _repository.GetByIdAsync(id);

        deleted.Should().BeNull();
    }

    private async Task SeedSchemaAsync()
    {
        await using var conn = new SqlConnection(_sqlContainer!.GetConnectionString());
        await conn.OpenAsync();

        await conn.ExecuteAsync("""
            CREATE TABLE Leads (
                IdLead        INT IDENTITY(1,1) PRIMARY KEY,
                IdWebsite     INT NOT NULL DEFAULT 1,
                IdContext     INT NOT NULL DEFAULT 1,
                IdContact     INT NULL,
                IdAgent       INT NULL,
                FirstName     NVARCHAR(100) NOT NULL,
                LastName      NVARCHAR(100) NOT NULL,
                Email         NVARCHAR(255) NULL,
                Phone         NVARCHAR(50)  NULL,
                Source        NVARCHAR(100) NULL,
                Status        NVARCHAR(50)  NULL,
                Type          NVARCHAR(50)  NULL,
                Notes         NVARCHAR(MAX) NULL,
                Budget        DECIMAL(18,2) NULL,
                PropertyType  NVARCHAR(100) NULL,
                SearchArea    NVARCHAR(255) NULL,
                IsDeleted     BIT NOT NULL DEFAULT 0,
                CreatedAt     DATETIME NOT NULL DEFAULT GETUTCDATE(),
                UpdatedAt     DATETIME NULL
            );

            CREATE PROCEDURE usp_CRM_GetLeadById @IdLead INT AS
                SELECT * FROM Leads WHERE IdLead = @IdLead AND IsDeleted = 0;

            CREATE PROCEDURE usp_CRM_CreateLead
                @IdWebsite INT, @IdContext INT,
                @IdContact INT = NULL, @IdAgent INT = NULL,
                @FirstName NVARCHAR(100), @LastName NVARCHAR(100),
                @Email NVARCHAR(255) = NULL, @Phone NVARCHAR(50) = NULL,
                @Source NVARCHAR(100) = NULL, @Status NVARCHAR(50) = NULL,
                @Type NVARCHAR(50) = NULL, @Notes NVARCHAR(MAX) = NULL,
                @Budget DECIMAL(18,2) = NULL, @PropertyType NVARCHAR(100) = NULL,
                @SearchArea NVARCHAR(255) = NULL
            AS
                INSERT INTO Leads (IdWebsite, IdContext, IdContact, IdAgent, FirstName, LastName,
                    Email, Phone, Source, Status, Type, Notes, Budget, PropertyType, SearchArea)
                VALUES (@IdWebsite, @IdContext, @IdContact, @IdAgent, @FirstName, @LastName,
                    @Email, @Phone, @Source, @Status, @Type, @Notes, @Budget, @PropertyType, @SearchArea);
                SELECT CAST(SCOPE_IDENTITY() AS INT);

            CREATE PROCEDURE usp_CRM_UpdateLead
                @IdLead INT, @IdContact INT = NULL, @IdAgent INT = NULL,
                @Status NVARCHAR(50) = NULL, @Type NVARCHAR(50) = NULL,
                @Notes NVARCHAR(MAX) = NULL, @Budget DECIMAL(18,2) = NULL,
                @PropertyType NVARCHAR(100) = NULL, @SearchArea NVARCHAR(255) = NULL
            AS
                UPDATE Leads
                SET IdContact = @IdContact, IdAgent = @IdAgent,
                    Status = @Status, Type = @Type, Notes = @Notes,
                    Budget = @Budget, PropertyType = @PropertyType,
                    SearchArea = @SearchArea, UpdatedAt = GETUTCDATE()
                WHERE IdLead = @IdLead;

            CREATE PROCEDURE usp_CRM_DeleteLead @IdLead INT AS
                UPDATE Leads SET IsDeleted = 1 WHERE IdLead = @IdLead;
            """);
    }

    private sealed class TestDbConnectionFactory(string connectionString) : IDbConnectionFactory
    {
        public System.Data.IDbConnection CreateCrmConnection() => new SqlConnection(connectionString);
        public System.Data.IDbConnection CreateListingsConnection() => new SqlConnection(connectionString);
        public System.Data.IDbConnection CreateListingAlertConnection() => new SqlConnection(connectionString);
    }
}
