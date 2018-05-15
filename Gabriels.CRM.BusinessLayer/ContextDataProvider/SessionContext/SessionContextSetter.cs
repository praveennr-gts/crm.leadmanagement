namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext
{
	public class SessionContextSetter : IContextSetter
	{
		public bool SetData(string key, object value)
		{
			if (System.Web.HttpContext.Current == null || System.Web.HttpContext.Current.Session == null) return false;

			System.Web.HttpContext.Current.Session[key] = value;
			
			return true;
		}
	}
}
