using Gabriels.CRM.Shared.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data;

public sealed class SqlConnectionFactory(IOptions<DatabaseOptions> opts) : IDbConnectionFactory
{
    private readonly DatabaseOptions _opts = opts.Value;

    public IDbConnection CreateCrmConnection() =>
        new SqlConnection(_opts.CrmConnectionString);

    public IDbConnection CreateListingsConnection() =>
        new SqlConnection(_opts.ListingsConnectionString);

    public IDbConnection CreateListingAlertConnection() =>
        new SqlConnection(_opts.ListingAlertConnectionString);
}
