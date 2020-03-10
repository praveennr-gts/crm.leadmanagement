namespace Gabriels.CRM.Common.ContextDataProvider.CookieContext
{
	public class CookieContextGetter : IContextGetter
	{
		public object GetData(string key)
		{
			if (System.Web.HttpContext.Current != null)
			{
				var cookie = System.Web.HttpContext.Current.Request.Cookies.Get(key);

				return cookie?.Value;
			}

			return null;
		}
	}
}
