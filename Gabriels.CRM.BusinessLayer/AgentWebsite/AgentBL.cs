using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class AgentBL : BaseBL, IAgentBL
	{
		private readonly IAgentDAL _agentDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public AgentBL(IAgentDAL agentDAL, IApplicationUserProvider applicationUserProvider)
		{
			_agentDAL = agentDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<Domain> GetDomainNameAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<Domain>(await _agentDAL.GetDomainNameAsync(user.IdAppUser, !user.IsBroker));
		}

		public async Task<bool> SetDomainNameAsync(string domainName, string subscriptionId, bool sslCertificateEnabled,
			bool isOwnDomain)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var rowsAffected = await _agentDAL.SetDomainNameAsync(user.IdAppUser, domainName, subscriptionId,
				sslCertificateEnabled, isOwnDomain, !user.IsBroker);
			return rowsAffected > 0;
		}

		public async Task<bool> GetAgentWebsiteDomainStatusCheck()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _agentDAL.GetAgentWebsiteDomainStatusCheck(user.IdAppUser, !user.IsBroker);
		}

        public async Task<BrokerWebsiteDomain> GetBrokerWebsiteDomainNameAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return Mapper.Map<BrokerWebsiteDomain>(await _agentDAL.GetBrokerWebsiteDomainNameAsync(user.IdAppUser));
        }

        public async Task<bool> SetBrokerWebsiteDomainNameAsync(string domainName, string sslCertificateFileName, string sslCertificateFilePath)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _agentDAL.SetBrokerWebsiteDomainNameAsync(user.IdAppUser, domainName, sslCertificateFileName, sslCertificateFilePath) > 0;
        }
    }
}
