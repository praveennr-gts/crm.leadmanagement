namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext
{
	public class HttpContextSetter : IContextSetter
	{
		public bool SetData(string key, object value)
		{
			if (System.Web.HttpContext.Current == null) return false;

			System.Web.HttpContext.Current.Items[key] = value;
			
			return true;
		}
	}
}
