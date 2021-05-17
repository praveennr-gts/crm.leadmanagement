using System.Net;
using System.Web;

namespace Gabriels.CRM.Common.HttpContextInfo
{
	public class HttpContextInfoProvider : IHttpContextInfoProvider
	{
		public string DomainName => HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()];
	}
}