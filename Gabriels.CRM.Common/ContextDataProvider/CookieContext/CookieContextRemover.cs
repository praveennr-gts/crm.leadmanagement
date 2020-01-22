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
	}
}
