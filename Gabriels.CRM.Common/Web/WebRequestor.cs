using System.Net;
using System.Threading.Tasks;

namespace Gabriels.CRM.Common.Web
{
	public class WebRequestor : IWebRequestor
	{
		private const string GetMethod = "GET";
		public async Task GetWithNoResultAsync(string url, string userAgent)
		{
			
			var request = (HttpWebRequest)WebRequest.Create(url);

			if (!string.IsNullOrEmpty(userAgent))
			{
				request.UserAgent = userAgent;
			}

			request.Method = GetMethod;

			await request.GetResponseAsync();
		}

		public async Task<HttpWebResponse> GetAsync(string url, string userAgent, int? timeout)
		{
			var request = (HttpWebRequest)WebRequest.Create(url);

			if (!string.IsNullOrEmpty(userAgent))
			{
				request.UserAgent = userAgent;
			}
			if (timeout != null)
			{
				request.Timeout = timeout.Value;
			}

			request.Method = GetMethod;

			return (HttpWebResponse)await request.GetResponseAsync();
		}
	}
}
