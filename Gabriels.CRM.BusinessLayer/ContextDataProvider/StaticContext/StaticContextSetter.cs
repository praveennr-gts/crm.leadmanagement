namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext
{
	public class StaticContextSetter: BaseStaticContext, IContextSetter
	{
		public bool SetData(string key, object value)
		{
			Store.AddOrUpdate(key, value, (k, v) => value);
			return true;
		}
	}
}
