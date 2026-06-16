using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public interface IAgentWebsiteSettingsBL
    {
        Task<AgentWebsiteSeo> GetSeoAsync(bool isDefault = false);

        Task<bool> SetSeoAsync(AgentWebsiteSeo seo);
    }
}
