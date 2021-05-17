using System.Net;
using Microsoft.AspNetCore.Http;

namespace Gabriels.CRM.Common.HttpContextInfo
{
	public class HttpContextInfoProvider : IHttpContextInfoProvider
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public HttpContextInfoProvider(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public HttpContext Current => _httpContextAccessor.HttpContext;

		public string DomainName => _httpContextAccessor.HttpContext.Request.Headers[HttpRequestHeader.Host.ToString()];
	}
}