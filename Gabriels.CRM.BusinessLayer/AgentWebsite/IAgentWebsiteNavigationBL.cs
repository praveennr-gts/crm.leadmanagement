using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public interface IAgentWebsiteNavigationBL
    {
        Task<string> GetNavigationAsync();

        Task<bool> SaveNavigationAsync(string currentPages);

        Task<IEnumerable<CustomPage>> GetCustomPageAsync(int? pageId);

        Task<bool> SaveCustomPageAsync(CustomPage customPage);

        Task<bool> RemoveCustomPageAsync(int pageId);

        Task<string> GetCustomPageMetaAsync(int pageId);

        Task<bool> SetCustomPageMetaAsync(int pageId, string meta);

        Task<CustomPage> SaveCustomPageWithResponseAsync(CustomPage customPage);

        Task<IEnumerable<VendorPage>> GetVendorPagesAsync(int? idSource = null);
    }
}
