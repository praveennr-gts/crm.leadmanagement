namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext
{
	public class SessionContextGetter : IContextGetter
	{
		public object GetData(string key)
		{
			return System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Session != null ? System.Web.HttpContext.Current.Session[key] : null;
		}
	}
}
