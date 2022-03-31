using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.Common.Web
{
	public class WebRequester : IWebRequester
	{
		private const string GetRequestMethod = "GET";
		private const string StringContentMediaTypeJson = "application/json";

		public async Task GetWithNoResultAsync(string url, string userAgent)
		{
			var request = CreateWebRequestWithUserAgent(url, userAgent);
			await request.GetResponseAsync();
		}

		private static HttpWebRequest CreateWebRequestWithUserAgent(string url, string userAgent)
		{
			var request = (HttpWebRequest) WebRequest.Create(url);
			request.Method = GetRequestMethod;
			if (!string.IsNullOrEmpty(userAgent))
			{
				request.UserAgent = userAgent;
			}

			return request;
		}

		public async Task<HttpWebResponse> GetVelocityUserAgentAsync(string url, string userAgent, int? timeout)
		{
			var request = CreateWebRequestWithUserAgent(url, userAgent);
			if (timeout != null)
			{
				request.Timeout = timeout.Value;
			}

			return (HttpWebResponse) await request.GetResponseAsync();
		}

		public async Task<string> GetAsync(string uri, string queryString)
		{
			var url = $"{uri}{queryString}";
			var request = (HttpWebRequest) WebRequest.Create(url);
			request.Method = GetRequestMethod;
			return await ReadResponseToEndAsync(request);
		}

		public async Task<string> ReadResponseToEndAsync(HttpWebRequest request)
		{
			try
			{
				using (var responseAsync = await request.GetResponseAsync())
				{
					using (var responseStream = responseAsync.GetResponseStream())
					{
						if (responseStream != null)
						{
							using (var reader = new StreamReader(responseStream))
							{
								return await reader.ReadToEndAsync();
							}
						}
						else
						{
							return string.Empty;
						}
					}
				}
			}
			catch (WebException ex)
			{
				if (ex.Status == WebExceptionStatus.ProtocolError && ex.Response != null)
				{
					var resp = (HttpWebResponse)ex.Response;
					if (resp.StatusCode == HttpStatusCode.NotFound)
					{
						return string.Empty;
					}
					else
					{
						throw ex;
					}
				}
				else
				{
					throw ex;
				}
			}
		}

			public async Task<string> PostAsync(string uri, string queryString, string data)
		{
			if (string.IsNullOrWhiteSpace(data))
			{
				return string.Empty;
			}

			var url = $"{uri}{queryString}";
			var content = new StringContent(data, Encoding.UTF8, StringContentMediaTypeJson);

			using (var client = new HttpClient())
			{
				var response = await client.PostAsync(url, content);
				var result = response.Content.ReadAsStringAsync().Result;
				return result;
			}
		}
	}
}
