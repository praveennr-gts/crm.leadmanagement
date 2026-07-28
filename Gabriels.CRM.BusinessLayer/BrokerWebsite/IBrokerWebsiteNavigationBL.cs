using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public interface IBrokerWebsiteNavigationBL
    {
        Task<string> GetNavigationAsync();

        Task<bool> SaveNavigationAsync(string currentPages);
    }
}
