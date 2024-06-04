using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
    public class BrokerDAL : BaseDataAccessLayer, IBrokerDAL
    {
        public BrokerDAL(ISqlConfigurationProvider sqlConfigurationProvider,
            IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<BrokerDomainInfo> GetDomainNameAsync(int idAppUser)
        {
            return await QueryFirstOrDefaultAsync<BrokerDomainInfo>("usp_CRM_BrokerWebsite_GetDomain", new
            {
                IdAppUser = idAppUser
            });
        }

        public async Task<int> SetDomainNameAsync(int idAppUser, string domainName, string sslCertificateFileName, string sslCertificateFilePath)
        {
            return await ExecuteAsync("usp_CRM_BrokerWebsite_SaveDomain", new
            {
                IdAppUser = idAppUser,
                DomainName = domainName,
                SSLCertificateFileName = sslCertificateFileName,
                SSLCertificateFilePath = sslCertificateFilePath
            });
        }

        public async Task<bool> GetBrokerWebsiteDomainStatusCheckAsync(int idAppUser)
        {
            return await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_GetDomainStatusCheck", new
            {
                IdAppUser = idAppUser
            });
        }
    }
}
