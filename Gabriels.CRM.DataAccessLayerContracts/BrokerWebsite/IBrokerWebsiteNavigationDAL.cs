using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
    public interface IBrokerWebsiteNavigationDAL
    {
        Task<string> GetNavigationAsync(int idAppUser);

        Task<int> SaveNavigationAsync(int idAppUser, string currentPages);
    }
}
