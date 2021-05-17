
using Microsoft.AspNetCore.Http;

namespace Gabriels.CRM.Common.HttpContextInfo
{
	public interface IHttpContextInfoProvider
	{
		HttpContext Current { get; }

		string DomainName { get; }
	}
}