using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public interface IAgentWebsiteNavigationBL
    {
        Task<string> GetNavigationAsync();

        Task<bool> SaveNavigationAsync(string currentPages);
    }
}
