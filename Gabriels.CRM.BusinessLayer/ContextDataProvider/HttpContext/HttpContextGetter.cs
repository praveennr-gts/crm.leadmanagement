namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext
{
	public class HttpContextGetter : IContextGetter
	{
		public object GetData(string key)
		{
			return System.Web.HttpContext.Current != null ? (System.Web.HttpContext.Current.Items.Contains(key) ? System.Web.HttpContext.Current.Items[key] : null) : null;
		}
	}
}
