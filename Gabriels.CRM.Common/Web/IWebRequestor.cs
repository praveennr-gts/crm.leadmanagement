using System.Net;
using System.Threading.Tasks;

namespace Gabriels.CRM.Common.Web
{
	public interface IWebRequestor
	{
		Task<HttpWebResponse> GetAsync(string url, string userAgent, int? timeout);
		Task GetWithNoResultAsync(string url);
	}
}