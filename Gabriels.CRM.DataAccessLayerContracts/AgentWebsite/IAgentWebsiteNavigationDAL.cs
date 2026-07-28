using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
    public interface IAgentWebsiteNavigationDAL
    {
        Task<string> GetNavigationAsync(int idAppUser);

        Task<int> SaveNavigationAsync(int idAppUser, string currentPages);
    }
}
