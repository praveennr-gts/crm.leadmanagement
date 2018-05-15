using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;

namespace Gabriels.CRM.BusinessLayer.Http
{
	public class HttpRequestor : BaseBL, IHttpRequestor
	{
		public async Task<string> GetPostResponseContentsAsync(string requestUri, string postData)
		{
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

			using (var client = new HttpClient())
			{
				var postContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(postData));
				postContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

				return await (await client.PostAsync(requestUri, postContent)).Content.ReadAsStringAsync();
			}
		}
	}
}
