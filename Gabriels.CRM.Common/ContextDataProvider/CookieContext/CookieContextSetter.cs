using System;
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

		public void RemoveData(string key)
		{
			if (System.Web.HttpContext.Current != null)
			{
				var expiredCookie = new HttpCookie(key)
				{
					Expires = DateTime.UtcNow.AddDays(-1)
				};
				System.Web.HttpContext.Current.Response.Cookies.Set(expiredCookie);
			}
		}
	}
}
