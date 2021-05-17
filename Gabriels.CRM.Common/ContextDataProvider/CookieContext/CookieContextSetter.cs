
using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.CookieContext
{
	public class CookieContextSetter : IContextSetter
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public CookieContextSetter(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public bool SetData(string key, object value)
		{
			_httpContextInfoProvider.Current?.Response.Cookies.Append(key, value.ToString());

			return true;
		}
	}
}
