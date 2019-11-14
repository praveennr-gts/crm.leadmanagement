using Gabriels.CRM.DataAccessLayer.Entities.Account;
using System.Net;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Account
{
	class AdminToolSSODAL : IAdminToolSSODAL
	{
		public async Task<AdminToolTokenInfo> GetTokenInfo(string url)
		{
			var request = (HttpWebRequest)WebRequest.Create(url);

			request.UserAgent = "Xcelerate";
			request.Timeout = 300000;
			request.Method = "GET";

			HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync();
			string token = response.GetResponseHeader("Token");
			string baseUrl = response.GetResponseHeader("BaseUrl");

			return new AdminToolTokenInfo { Token = token, BaseUrl = baseUrl };
		}
	}
}
