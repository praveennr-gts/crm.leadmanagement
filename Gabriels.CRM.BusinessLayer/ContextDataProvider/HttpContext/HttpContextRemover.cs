namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext
{
	public class HttpContextRemover : IContextRemover
	{
		public bool RemoveData(string key)
		{
			if (System.Web.HttpContext.Current == null || !System.Web.HttpContext.Current.Items.Contains(key)) return false;

			System.Web.HttpContext.Current.Items.Remove(key);

			return true;
		}
	}
}
