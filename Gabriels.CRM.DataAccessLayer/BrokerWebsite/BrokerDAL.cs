using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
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

        public async Task<IEnumerable<AdminUserInfo>> GetAdminUsersAsync(int idAccountGroup, int idAccount)
        {
            return await QueryAsync<AdminUserInfo>("usp_BrokerWebsite_GetAdminUser", new
            {
                IdAccountgroup = idAccountGroup,
                IdAccount = idAccount
            });
        }

        public async Task<int> AddAdminUserAsync(int idAccountGroup, int idAccount, string name, string email, string profileImageUrl, bool active)
        {
            return await ExecuteAsync("usp_BrokerWebsite_AddAdminUser", new
            {
                IdAccountgroup = idAccountGroup,
                IdAccount = idAccount,
                Name = name,
                Email = email,
                ProfileImageUrl = profileImageUrl,
                Active = active
            });
        }

        public async Task<int> UpdateAdminUserAsync(int idAccountGroup, int idAccount, int idAppUser, string name, string email, string profileImageUrl, bool active)
        {
            return await ExecuteAsync("usp_BrokerWebsite_UpdateAdminUser", new
            {
                IdAccountgroup = idAccountGroup,
                IdAccount = idAccount,
                IdAppuser = idAppUser,
                Name = name,
                Email = email,
                ProfileImageUrl = profileImageUrl,
                Active = active
            });
        }

        public async Task<int> DeleteAdminUserAsync(int idAccountGroup, int idAccount, int idAppUser)
        {
            return await ExecuteAsync("usp_BrokerWebsite_DeleteAdminUser", new
            {
                IdAccountgroup = idAccountGroup,
                IdAccount = idAccount,
                IdAppuser = idAppUser
            });
        }
    }
}
