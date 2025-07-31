namespace Gabriels.CRM.Common.ContextDataProvider.HttpContext
{
	public class HttpContextSetter : IContextSetter
	{
		public bool SetData(string key, object value)
		{
			if (System.Web.HttpContext.Current == null) return false;

			System.Web.HttpContext.Current.Items[key] = value;
			
			return true;
		}

		public void RemoveData(string key)
		{
			if (System.Web.HttpContext.Current != null)
			{
				System.Web.HttpContext.Current.Items.Remove(key);
			}
		}
	}
}
