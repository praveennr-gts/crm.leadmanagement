using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
    public interface IBrokerDAL
    {
        Task<BrokerDomainInfo> GetDomainNameAsync(int idAppUser);

        Task<int> SetDomainNameAsync(int idAppUser, string domainName, string sslCertificateFileName, string sslCertificateFilePath);

        Task<bool> GetBrokerWebsiteDomainStatusCheckAsync(int idAppUser);
    }
}
