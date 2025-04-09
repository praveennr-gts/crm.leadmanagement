using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IBrokerProxyBL
	{
		Task<string> GetMlsApprovalStatusAsync(string adminApiUrl, int idWebsite, int idMls);
	}
}
