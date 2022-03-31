using Gabriels.CRM.Common.Web;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using System.Net;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Account
{
	class AdminToolSSODAL : IAdminToolSSODAL
	{
		private IWebRequester _webRequester;
		private const string VelocityUserAgent = "Velocity";
		public AdminToolSSODAL(IWebRequester webRequester)
		{
			_webRequester = webRequester;
		}
		public async Task<AdminToolTokenInfo> GetTokenInfo(string url)
		{
			var request = (HttpWebRequest)WebRequest.Create(url);

			var response = await _webRequester.GetVelocityUserAgentAsync(url, VelocityUserAgent, 300000);
			var token = response.GetResponseHeader("Token");
			var baseUrl = response.GetResponseHeader("BaseUrl");

			return new AdminToolTokenInfo { Token = token, BaseUrl = baseUrl };
		}
	}
}
