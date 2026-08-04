using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
    public interface IAgentWebsiteNavigationDAL
    {
        Task<string> GetNavigationAsync(int idAppUser);

        Task<int> SaveNavigationAsync(int idAppUser, string currentPages);

        Task<IEnumerable<CustomPageInfo>> GetCustomPageAsync(int idAppUser, int? pageId);

        Task<int> SaveCustomPageAsync(int idAppUser, CustomPageInfo customPageInfo);

        Task<int> RemoveCustomPageAsync(int idAppUser, int pageId);

        Task<string> GetCustomPageMetaAsync(int idAppUser, int pageId);

        Task<int> SetCustomPageMetaAsync(int idAppUser, int pageId, string meta);

        Task<CustomPageInfo> SaveCustomPageWithResponseAsync(int idAppUser, CustomPageInfo customPageInfo);

        Task<IEnumerable<VendorPageInfo>> GetVendorPagesAsync(int idAppUser, int? idSource = null);
    }
}
