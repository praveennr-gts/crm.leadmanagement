using System.Net;
using Gabriels.CRM.Common.HttpContextInfo;
using Microsoft.AspNetCore.Http;

namespace Gabriels.CRM.ApplicationService.Core.HttpContextInfo
{
	public class CoreHttpContextInfoProvider : IHttpContextInfoProvider
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public CoreHttpContextInfoProvider(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}
		public string DomainName => _httpContextAccessor.HttpContext.Request.Headers[HttpRequestHeader.Host.ToString()];
	}
}