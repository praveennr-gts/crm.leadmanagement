using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.CookieContext
{
	public class CookieContextGetter : IContextGetter
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public CookieContextGetter(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public object GetData(string key)
		{
			if (_httpContextInfoProvider.Current != null)
			{
				var cookie = _httpContextInfoProvider.Current.Request.Cookies.ContainsKey(key) ? _httpContextInfoProvider.Current.Request.Cookies[key] : null;

				return cookie;
			}

			return null;
		}
	}
}
