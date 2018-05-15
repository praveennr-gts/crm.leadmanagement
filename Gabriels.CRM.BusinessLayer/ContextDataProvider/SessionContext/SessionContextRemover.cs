namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext
{
	public class SessionContextRemover : IContextRemover
	{
		public bool RemoveData(string key)
		{
			if (System.Web.HttpContext.Current == null || System.Web.HttpContext.Current.Session == null) return false;

			System.Web.HttpContext.Current.Session.Remove(key);

			return true;
		}
	}
}
