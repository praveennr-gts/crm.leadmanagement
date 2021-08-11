using System.Collections.Generic;
using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.CookieContext
{
	public class CookieContextRemover : IContextRemover
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public CookieContextRemover(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public bool RemoveData(string key)
		{
			if (_httpContextInfoProvider.Current == null) return false;

			_httpContextInfoProvider.Current.Response.Cookies.Delete(key);

			return true;
		}

		public IEnumerable<string> GetAllKeys()
		{
			return _httpContextInfoProvider.Current.Request.Cookies.Keys;
		}
	}
}
