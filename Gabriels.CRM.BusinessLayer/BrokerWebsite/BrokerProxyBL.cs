using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class BrokerProxyBL : IBrokerProxyBL
	{
		private readonly IAdminToolBL _adminToolBL;

		public BrokerProxyBL(IAdminToolBL adminTooBL)
		{
			_adminToolBL = adminTooBL;
		}

		public async Task<string> GetMlsApprovalStatusAsync(string adminApiUrl, int idWebsite, int idMls)
		{
			var result = await _adminToolBL.GetMlsApprovalStatusAsync(adminApiUrl, idWebsite, idMls);
			return string.IsNullOrWhiteSpace(result) ? string.Empty : result;
		}
	}
}
