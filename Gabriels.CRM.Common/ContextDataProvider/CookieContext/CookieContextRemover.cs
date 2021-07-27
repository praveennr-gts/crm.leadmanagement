using System.Collections.Generic;

namespace Gabriels.CRM.Common.ContextDataProvider.CookieContext
{
	public class CookieContextRemover : IContextRemover
	{
		public bool RemoveData(string key)
		{
			if (System.Web.HttpContext.Current == null) return false;
			
			System.Web.HttpContext.Current.Response.Cookies.Remove(key);

			return true;
		}

		public IEnumerable<string> GetAllKeys()
		{
			return System.Web.HttpContext.Current.Response.Cookies.AllKeys;
		}
	}
}
