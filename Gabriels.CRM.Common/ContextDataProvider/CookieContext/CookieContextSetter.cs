using System.Web;

namespace Gabriels.CRM.Common.ContextDataProvider.CookieContext
{
	public class CookieContextSetter : IContextSetter
	{
		public bool SetData(string key, object value)
		{
			if (System.Web.HttpContext.Current != null)
			{
				System.Web.HttpContext.Current.Response.Cookies.Set(new HttpCookie(key, value.ToString()));
			}

			return true;
		}
	}
}
