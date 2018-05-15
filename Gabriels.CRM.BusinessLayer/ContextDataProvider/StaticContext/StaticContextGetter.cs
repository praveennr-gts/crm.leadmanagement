namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext
{
	public class StaticContextGetter : BaseStaticContext, IContextGetter
	{
		public object GetData(string key)
		{
			return Store.ContainsKey(key) ? Store[key] : null;
		}
	}
}
