using System.Data;

namespace Gabriels.CRM.Infrastructure.Data;

/// <summary>Replaces direct SqlConnection creation scattered across legacy DAL classes.</summary>
public interface IDbConnectionFactory
{
    IDbConnection CreateCrmConnection();
    IDbConnection CreateListingsConnection();
    IDbConnection CreateListingAlertConnection();
}
