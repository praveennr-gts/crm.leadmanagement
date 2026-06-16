using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
    public interface IAgentWebsiteSettingsDAL
    {
        Task<AgentWebsiteSeoInfo> GetSeoAsync(int idAppUser);

        Task<AgentWebsiteSeoInfo> GetDefaultSeoAsync(int idAppUser);

        Task<int> SetSeoAsync(int idAppUser, AgentWebsiteSeoInfo seo);
    }
}
