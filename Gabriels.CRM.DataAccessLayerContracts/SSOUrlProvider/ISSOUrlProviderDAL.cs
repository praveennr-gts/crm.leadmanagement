using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.SSOUrlProvider
{
	public interface ISSOUrlProviderDAL
	{
		
		Task<string> GetAgentCmsWebsiteUrlAsync(string authenticationToken);
	}
}
