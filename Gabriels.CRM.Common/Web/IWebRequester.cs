using System.Net;
using System.Threading.Tasks;

namespace Gabriels.CRM.Common.Web
{
	public interface IWebRequester
	{
		Task GetWithNoResultAsync(string url, string userAgent);

		Task<HttpWebResponse> GetVelocityUserAgentAsync(string url, string userAgent, int? timeout);

		Task<string> GetAsync(string uri, string queryString);

		Task<string> PostAsync(string uri, string queryString, string data);
	}
}
